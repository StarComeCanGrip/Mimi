using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text;

namespace MxClient.Core.Data;

public static class AngelConfigReader
{
    public static IReadOnlyList<string> ReadDocuments(byte[] packedOrRaw)
    {
        ArgumentNullException.ThrowIfNull(packedOrRaw);
        if (packedOrRaw.Length == 0) throw new InvalidDataException("Angel.config 为空");
        if (packedOrRaw[0] == 11) return ReadXmlDocuments(packedOrRaw, null);
        if (packedOrRaw.Length < 7) throw new InvalidDataException($"Angel.config 容器头不完整: {packedOrRaw.Length} B");
        uint compressedLength = BinaryPrimitives.ReadUInt32BigEndian(packedOrRaw.AsSpan(1, 4));
        ushort documentCount = BinaryPrimitives.ReadUInt16BigEndian(packedOrRaw.AsSpan(5, 2));
        if (compressedLength != packedOrRaw.Length - 7)
            throw new InvalidDataException($"Angel.config 压缩段长度不符: header={compressedLength}, file={packedOrRaw.Length - 7}");
        using var input = new MemoryStream(packedOrRaw, 7, (int)compressedLength, writable: false);
        using var compressed = new ZLibStream(input, CompressionMode.Decompress);
        using var output = new MemoryStream();
        compressed.CopyTo(output);
        if (output.Length == 0) throw new InvalidDataException("Angel.config 解压结果为空");
        return ReadXmlDocuments(output.ToArray(), documentCount);
    }

    private static IReadOnlyList<string> ReadXmlDocuments(byte[] data, int? expectedCount)
    {
        var documents = new List<string>(expectedCount ?? 32);
        int offset = 0;
        while (offset < data.Length)
        {
            int start = offset;
            if (data[offset++] != 11)
                throw new InvalidDataException($"文档 #{documents.Count} 缺少 AMF3 XML 标记: offset={start}, byte=0x{data[start]:X2}");
            uint header = ReadU29(data, ref offset);
            if ((header & 1) == 0)
                throw new InvalidDataException($"文档 #{documents.Count} 是 AMF3 引用，不是字面量: offset={start}");
            uint length = header >> 1;
            if (length > data.Length - offset)
                throw new InvalidDataException($"文档 #{documents.Count} 长度越界: length={length}, remaining={data.Length - offset}, offset={start}");
            documents.Add(Encoding.UTF8.GetString(data, offset, (int)length));
            offset += (int)length;
        }
        if (expectedCount.HasValue && documents.Count != expectedCount.Value)
            throw new InvalidDataException($"Angel.config 文档数不符: header={expectedCount.Value}, actual={documents.Count}");
        return documents;
    }

    // AMF3 uses three 7-bit groups followed by an optional full 8-bit group.
    private static uint ReadU29(byte[] data, ref int offset)
    {
        uint value = 0;
        for (int i = 0; i < 3; i++)
        {
            if (offset >= data.Length) throw new InvalidDataException("AMF3 U29 截断");
            byte next = data[offset++];
            value = (value << 7) | (uint)(next & 0x7F);
            if ((next & 0x80) == 0) return value;
        }
        if (offset >= data.Length) throw new InvalidDataException("AMF3 U29 截断");
        return (value << 8) | data[offset++];
    }
}
