using dnlib.DotNet;

internal sealed class GeneratedRemovalReachability
{
    public HashSet<string> Types { get; } = [];
    public HashSet<string> Members { get; } = [];

    public GeneratedRemovalReachability(ModuleDef module, string assembly, HashSet<string> approved)
    {
        var graph = new Dictionary<object, HashSet<object>>();
        var roots = new HashSet<object>();
        bool Synthetic(TypeDef type) => type.Name.StartsWith("<") && type.CustomAttributes.Any(a => a.TypeFullName == "System.Runtime.CompilerServices.CompilerGeneratedAttribute")
            || type.DeclaringType != null && Synthetic(type.DeclaringType);
        string Key(IMemberDef member) => assembly + ":" + member.DeclaringType.FullName + "::" + member.Name;
        void Add(object from, object? to)
        {
            if (to is TypeDef type && type.Module == module || to is MethodDef method && method.Module == module || to is FieldDef field && field.Module == module)
                graph[from].Add(to);
        }
        void TypeReference(object from, ITypeDefOrRef? type)
        {
            if (type is TypeSpec spec) Signature(from, spec.TypeSig);
            else if (type != null) Add(from, type.ResolveTypeDef());
        }
        void Signature(object from, TypeSig? type)
        {
            if (type == null) return;
            if (type is GenericInstSig generic)
            {
                Signature(from, generic.GenericType);
                foreach (var argument in generic.GenericArguments) Signature(from, argument);
            }
            else if (type is TypeDefOrRefSig named) TypeReference(from, named.TypeDefOrRef);
            else Signature(from, type.Next);
        }
        void MethodReference(object from, IMethod method)
        {
            Add(from, method.ResolveMethodDef());
            if (Definition(method.DeclaringType) is { } declaring)
                foreach (var candidate in declaring.Methods.Where(m => m.Name == method.Name)) Add(from, candidate);
            TypeReference(from, method.DeclaringType);
            if (method is MethodSpec spec)
                foreach (var argument in spec.GenericInstMethodSig.GenericArguments) Signature(from, argument);
        }
        TypeDef? Definition(ITypeDefOrRef type) => type is TypeSpec { TypeSig: GenericInstSig generic }
            ? generic.GenericType.TypeDefOrRef.ResolveTypeDef() : type.ResolveTypeDef();
        void FieldReference(object from, IField field)
        {
            Add(from, field.ResolveFieldDef());
            if (Definition(field.DeclaringType) is { } declaring)
                foreach (var candidate in declaring.Fields.Where(f => f.Name == field.Name)) Add(from, candidate);
            TypeReference(from, field.DeclaringType);
        }
        var types = module.GetTypes().ToArray();
        foreach (var type in types)
        {
            graph.Add(type, []);
            foreach (var field in type.Fields) graph.Add(field, []);
            foreach (var method in type.Methods) graph.Add(method, []);
        }
        foreach (var type in types)
        {
            if (!Synthetic(type)) roots.Add(type);
            TypeReference(type, type.BaseType);
            foreach (var contract in type.Interfaces) TypeReference(type, contract.Interface);
            // A reachable type can execute static initialization or virtual/interface callbacks.
            foreach (var method in type.Methods.Where(m => m.IsStaticConstructor || m.IsVirtual || type.Name.StartsWith("<>f__AnonymousType"))) Add(type, method);
            foreach (var field in type.Fields)
            {
                if (!Synthetic(type) && !field.Name.StartsWith("<")) roots.Add(field);
                Add(field, type);
                Signature(field, field.FieldType);
            }
            foreach (var method in type.Methods)
            {
                if (!Synthetic(type) && (!method.Name.StartsWith("<") || method.IsPublic || method.IsFamily || method.IsFamilyOrAssembly)
                    && !approved.Contains(Key(method))) roots.Add(method);
                Add(method, type);
                Signature(method, method.ReturnType);
                foreach (var parameter in method.MethodSig.Params) Signature(method, parameter);
                if (!method.HasBody) continue;
                foreach (var local in method.Body.Variables) Signature(method, local.Type);
                foreach (var handler in method.Body.ExceptionHandlers) TypeReference(method, handler.CatchType);
                foreach (var instruction in method.Body.Instructions)
                {
                    switch (instruction.Operand)
                    {
                        case MemberRef member when member.IsFieldRef:
                            FieldReference(method, member); break;
                        case IMethod called: MethodReference(method, called); break;
                        case IField field: FieldReference(method, field); break;
                        case ITypeDefOrRef referenced: TypeReference(method, referenced); break;
                    }
                }
            }
        }
        var live = new HashSet<object>(roots);
        var queue = new Queue<object>(roots);
        while (queue.TryDequeue(out var current))
            foreach (var target in graph[current]) if (live.Add(target)) queue.Enqueue(target);
        foreach (var type in types)
        {
            if (Synthetic(type) && !live.Contains(type)) Types.Add(type.FullName);
            foreach (var method in type.Methods)
                if ((Synthetic(type) || method.Name.StartsWith("<")) && !live.Contains(method)) Members.Add(Key(method));
            foreach (var field in type.Fields)
                if ((Synthetic(type) || field.Name.StartsWith("<")) && !live.Contains(field)) Members.Add(Key(field));
        }
    }
}
