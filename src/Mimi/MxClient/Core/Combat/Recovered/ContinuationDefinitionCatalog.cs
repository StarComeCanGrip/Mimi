using System;
using System.Collections.Generic;
using System.Linq;
using MxClient.Core.Combat.Recovered;
using Mimi.Deobfuscation;






namespace MxClient.Core.Combat.Recovered;

internal static class ContinuationDefinitionCatalog
{
	internal static readonly IReadOnlyDictionary<uint, ContinuationDefinition> ApTgtvAYRix;

	static ContinuationDefinitionCatalog()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		ApTgtvAYRix = new ContinuationDefinition[383]
		{
			new ContinuationDefinition(44u, 2, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Stop, "skill:5d352be5558b81140fe3c015a", "eca2b2c2e4e3fbaaffd956958a2225c220e70b9557ee8db8d2f39353f09a153c", 2, false, true, false, false, true, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(140u, 0, true, ContinuationTimingBasis.ControlPause, ContinuationDecision.Stop, "skill:5d352be5558b81140fe3c05aa", "f8882f99e738c2997b34160424666b0b403624d31fe3ccafae5bd6c27de12cf6", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(145u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5d352be5558b81140fe3c05da", "ea36bca59ece7e3227eb9894695f61784c410945a123451dcbbe66a1bbfd565a", 5, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(150u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Stop, "skill:5d352be5558b81140fe3c061a", "dc47e744c60077addff1bb92d7edbeea8bee5617bc1626dee80618a8299460a3", 5, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(152u, 2, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Stop, "skill:5d352be5558b81140fe3c063a", "fcf88a6b17797eeea13294c3420b3f9e0e6c5f87f111520532ec1ee36cae8de7", 2, false, false, false, false, true, true, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(194u, 5, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Stop, "skill:5d352be5558b81140fe3c08aa", "3835e950995624244f09cba8c11745c28c4be4c7ee7bcba81c5e495bdc21f781", 5, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(195u, 5, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Continue, "skill:5d352be5558b81140fe3c08ba", "34ac322af4c86502f6f2bd2ca7c948a697e34439b78db4c6f6921b46920ac37f", 5, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(210u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Stop, "skill:5d352be5558b81140fe3c099a", "a349b44758447700ebaeb68197dd88a6d1ad10f279b2816e166067236f00779f", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(227u, 2, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5d352be5558b81140fe3c0a8a", "8297369a3bb015104c193c54e1edc76a660ed5f21a0269d48c131692c2358d2f", 2, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(240u, 2, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Stop, "skill:5d352be5558b81140fe3c0b2a", "5ad7a693b8c32ea1e2e9abd29a9a360c0472dc4af509054178ce9f0c0ceb9672", 2, false, false, false, false, false, true, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(246u, 2, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Stop, "skill:606d6eb3e636872a8090e7cda", "212c3e77c810294b26cf50c749dbdec0612fb98c84098a5d9b40b14cfb96c3ba", 2, false, false, false, false, false, true, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(331u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Continue, "skill:5d352be5558b81140fe3c0ffa", "0dcb622cd51882848e366fa91f72ddc9ca99e751e7e705c47871e1030f82f140", 5, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(342u, 16, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5d352be5558b81140fe3c108a", "697202260c7012cab913facd67863dd036a66a849f6ff687f8b25dd336f424d8", 16, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(349u, 2, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5d352be5558b81140fe3c10fa", "256e1f31e6ee69f3f27a92480b815549642d9009d080d44b9c1bede7be6083b8", 2, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(379u, 5, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Stop, "skill:5d352be5558b81140fe3c12ca", "407c11120d835449500e51bbfed11e4d071604f0c1dc7a29d2ce24e916e7911d", 5, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(381u, 5, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Continue, "skill:5d352be5558b81140fe3c12ea", "e98b78bb7f84c39d84b3e56fd690255d5bd338fd9db09c05aac6fa547fef3e10", 5, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(399u, 2, true, ContinuationTimingBasis.ControlPause, ContinuationDecision.Stop, "skill:5d352be5558b81140fe3c13ea", "2e7e43a948d70e983840fbb8f34b6d75357f54116648a0f269130a8ea1d842f2", 2, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(463u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5d352be5558b81140fe3c171a", "67b64e008d4615d5e2de738890f51d3258be434e36e5c8332c77898351d113a0", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(502u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5d352be5558b81140fe3c198a", "c896823c521d0b90b053772c7d09c55f734e4f545cc7afeda55a9b9a8d987f8f", 0, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(520u, 5, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Continue, "skill:5d352be5558b81140fe3c1aaa", "86ba472b014c47eebbb60cae146f11b4cae896177e14b365cb171f04849da5b0", 5, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(539u, 3, false, ContinuationTimingBasis.NaturalWindow, ContinuationDecision.Stop, "skill:5d352be5558b81140fe3c1bda", "9522cfd8dd71d4cd49d45f17f0cb8c2f754ba7002fcfcb985240d36d72ee62d7", 3, false, false, false, false, false, true, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(614u, 6, false, ContinuationTimingBasis.SuccessfulHits, ContinuationDecision.Stop, "skill:5d352be5558b81140fe3c208a", "8a8fca63fe0c65484117e1a99f7c61adfac4efd8130cfa8bd08dc9c606c87a93", 6, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(629u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Stop, "skill:5d352be5558b81140fe3c217a", "0d7028cb13ed6a3496cf96c89db7835aee3eb0573728e9d9177874749c694301", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(648u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Stop, "skill:5d352be5558b81140fe3c229a", "372e952af8cb811a60b494365c7e22224f97e0129e41bba6c3919d4f91b7c241", 5, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(649u, 5, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Stop, "skill:5d352be5558b81140fe3c22aa", "640188b03d614b3811f8cd666b85bce1ae3bc8e1765883dbacb58e5cdfc091f5", 5, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(764u, 5, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Continue, "skill:5d352be5558b81140fe3c237a", "66ddb02058a7cc8d5de01fa52ca17c5027b7ff57869411ba73c652aec1dddc9d", 5, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(905u, 5, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Continue, "skill:5d352be5558b81140fe3c269a", "1cf8da267bbbef1e08d704322c6b732c4af501fa5c1af31eddaeb583fb46d7b1", 5, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(906u, 5, false, ContinuationTimingBasis.NaturalWindow, ContinuationDecision.Unknown, "skill:5d352be5558b81140fe3c26aa", "db2704f1dc51a351d03b6718ecf5b30c143aea9fb4b601e7e6aa600edffa49e8", 5, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(941u, 3, false, ContinuationTimingBasis.NaturalWindow, ContinuationDecision.Unknown, "skill:5d352be5558b81140fe3c26da", "3750c75e8004faf280ee26a10ec35601e3a796244a7f892e107edd84bc7665a3", 3, false, false, false, false, false, true, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(963u, 2, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5d352be5558b81140fe3c27aa", "1971a0f852683c3a251309c4b210d9a022fe5dd4a693db2b27dad99ee0429dc8", 2, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(1005u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5d352be5558b81140fe3c27fa", "89624d8d7ce01f5f88663a2dcc3abc7738738502872918828ce6f1f770ec1763", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(1086u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Continue, "skill:5d352be5558b81140fe3c2b8a", "06033bf63dc4769b16c04921990044092dda19cce401180d492a4ca95c60b082", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(1104u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Continue, "skill:5d352be5558b81140fe3c2caa", "9988223f6743b5807f70d5d76b00e9fc48385f64b0fa13161ca2b78accf3cf15", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(1105u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Stop, "skill:5d352be5558b81140fe3c2cba", "d277319e44141bf1a693a3a3a3a84336078ad65498867a4859706ef51915f93e", 5, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(1112u, 2, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5d352be5558b81140fe3c2d2a", "f29c9c0cd95368806e9c3bb20dbf7681bd8bc4abeda1f497bbb4b248fef5bb08", 2, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(1182u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Continue, "skill:5d352be5558b81140fe3c312a", "7122d6d355bb19af2e7b1eff1318b4ab3a9d162839c3102f3ca874e6c890b976", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(1228u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5d352be5558b81140fe3c33ea", "dfeafa2bc43215407660205124c35e75edcc163e045c6eeafa9bd554eeca4d1a", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(1301u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5d352be5558b81140fe3c380a", "fb26eb753d4cd1110266dba5b59355436dff5ed1df8117d818fb01162a6e5b19", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(1305u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5d352be5558b81140fe3c384a", "68b4637f088b2182fed2c23ba5c51ae7d34e347ed542fc215a8a4fd3de8d4c35", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(1312u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5d352be5558b81140fe3c38ba", "2829895028b9cfd01048b2d517b57ab691b77a4937321d32bed3f63ec0de859e", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(1372u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5d352be5558b81140fe3c3b6a", "d3d9695b96f2bd79cd37a8eca00c78ba07174cd6e70ddcd6b8964ee59cbb01ac", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(1435u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5d352be5558b81140fe3c3f4a", "894f988d8f3731a0408cda0a65c3c2aaf1d0669fb668212959118c8285fe4385", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(1440u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5d352be5558b81140fe3c3f9a", "55cf0106312380dc5421b08e41f96a434a05f1f95a89b7dda551814deb11f803", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(1448u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5d352be5558b81140fe3c401a", "7489797b711f492550dc663d661310edcc810fbfab69b29b97b5b11622621359", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(1508u, 4, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5d352be5558b81140fe3c43ca", "2d816f0cbfd30bf7de845338ae673786c366327a749e0f075cbe73ffb1949ad9", 4, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(1516u, 2, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5d352be5558b81140fe3c444a", "1c53d9d4b888b1a6dc44f001fbe25684181544e86560da3ff0858893267f52d2", 2, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(1547u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5d352be5558b81140fe3c463a", "cda26c14c9635e591739c0c4680aa8055d35ad4e1f996487c7bd4bb6d8b42ce0", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(1555u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Continue, "skill:5d352be5558b81140fe3c46ba", "26d2af8d734fb76fb6971dcac8b74b30873069c95bd67cad523a9490fa8d73a7", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(1580u, 5, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Continue, "skill:5d352be5558b81140fe3c484a", "d26561d3ca44ff74418539b317a70300fc3a412fa7986992d370a4bbdf3bb08c", 5, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(1591u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5d352be5558b81140fe3c48fa", "eddbcce2fc832a681f8c01b8b351d1406d6319b9d32c9f74ab72cd696ca48548", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(1599u, 2, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Stop, "skill:5d352be5558b81140fe3c497a", "8041444482850cb09a25129a7b95168e8a651df1229ee87293ee267b878d7a29", 2, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(1607u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Continue, "skill:5d352be5558b81140fe3c49fa", "e8105b45e48b51c13ea40fbb9414b8fb707d2c7c91b4ff05af6e4f0f081065ac", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(1614u, 4, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5d352be5558b81140fe3c4a6a", "a924c31df401407288da7442b23ef75df0f0aa30af13b8b505c3c1176ac09582", 4, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(1659u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Continue, "skill:5d352be5558b81140fe3c4cfa", "3db93f75a4d1d47a6339f399a0dead4379ce1566df80aacb9a7de713dbf49802", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(1665u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Continue, "skill:5d352be5558b81140fe3c4d4a", "ddc28586ce3b5e0deb5d5a13a2572e1fc10a04d91df51f8fccf15afb8b681d13", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(1672u, 4, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5d352be5558b81140fe3c4dba", "8288daf10111a89bdac3a0a33cef95164b51b4e81f2d5c130828ba614beb0167", 4, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(1693u, 3, false, ContinuationTimingBasis.NaturalWindow, ContinuationDecision.Unknown, "skill:5d352be5558b81140fe3c4e7a", "ac0ba8d2be626bb0076b3509b6c25e91b7f0334fbc70f6184ce57f903e05bdfa", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(1697u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Continue, "skill:5d352be5558b81140fe3c4eba", "b57cccd1c53af9783e22ddb02631a5796e87a461a1dc6c1c593a432c270eb640", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(1755u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5d352be5558b81140fe3c51ca", "a14823369aab877162e540dfae287f94985d2fa9b737234e9557fe14787c8c8d", 3, false, false, false, false, false, false, new ContinuationRefund[1]
			{
				new ContinuationRefund(ContinuationRefundScope.Specific, 2, 0, 1756u)
			}),
			new ContinuationDefinition(1770u, 2, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5d352be5558b81140fe3c52ba", "4df637f21576e6f23522321036292985a5563f4f8e75ccfb5b1f46ffbea38039", 2, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(1771u, 4, false, ContinuationTimingBasis.NaturalWindow, ContinuationDecision.Continue, "skill:5d352be5558b81140fe3c52ca", "9201379b5fe0799b6ca70c4f200c6f22f8003899c647fe4cc94269f1233100d5", 4, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(1790u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5d352be5558b81140fe3c53fa", "82d146685e6df6f6d3afe1d17d185870c5e63886c7445b1f67301b7cdbd10317", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(1793u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Continue, "skill:5d352be5558b81140fe3c542a", "40f761e458e8baa763d8a589384f46fc0506552cb8be6479a241c5438b756062", 3, false, false, false, false, false, false, new ContinuationRefund[1]
			{
				new ContinuationRefund(ContinuationRefundScope.SelfMiss, 2)
			}),
			new ContinuationDefinition(1802u, 2, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5d352be5558b81140fe3c54ba", "7c7abe413ff16f98ce20e3972964fae70e725b1cd971849daf816b103b138fb8", 2, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(1808u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5d352be5558b81140fe3c551a", "d09e3eb8fa7c656ed895e10b283bd8b63f081853e3b706d8bcd39a9d62b9dc84", 4, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(1818u, 3, false, ContinuationTimingBasis.NaturalWindow, ContinuationDecision.Unknown, "skill:5d352be5558b81140fe3c55ba", "0c5578bfb966b123eb6808c8b488833f6aded71be8ff43fc197e4b195c559c74", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(1819u, 2, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Stop, "skill:5d352be5558b81140fe3c55ca", "c1addbb0200f0ed42eaf62e0a22fa4a805dd5234b40df177667ac80487a11c74", 2, false, false, false, false, false, false, new ContinuationRefund[1]
			{
				new ContinuationRefund(ContinuationRefundScope.FirstSlot, 2, 2)
			}),
			new ContinuationDefinition(1826u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5d352be5558b81140fe3c563a", "b705b013071653f91b3b716bac243c13cf0bc3d7ec733581292719ce53a0b7c2", 3, false, false, false, false, false, false, new ContinuationRefund[1]
			{
				new ContinuationRefund(ContinuationRefundScope.Specific, 3, 3, 1827u)
			}),
			new ContinuationDefinition(1832u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Continue, "skill:5d352be5558b81140fe3c569a", "cec2889407b3f1ba1c5a1d77fad9144de26a3552fdc6359aed46c6bbcefa42d0", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(1833u, 4, false, ContinuationTimingBasis.NaturalWindow, ContinuationDecision.Unknown, "skill:5d352be5558b81140fe3c56aa", "15cd1d0eb07a387aee378ed9ec1481d54d8ad7a8cdc012f8bbbdbf47b93a4b69", 4, false, false, false, false, false, false, new ContinuationRefund[1]
			{
				new ContinuationRefund(ContinuationRefundScope.OtherSkill, 2)
			}),
			new ContinuationDefinition(1840u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5d352be5558b81140fe3c571a", "f3f509e6bef6bdebb920f8235e0c58d0d943962eba426f449a2ddec79d2994c6", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(1856u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Continue, "skill:5d352be5558b81140fe3c581a", "33fd108016c4a899ca3c8ee702e840d2292038886a04d7032a24b9c79d0df5db", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(1857u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5d352be5558b81140fe3c582a", "3e2874dd3e363884a9219148588dd3a08b605d571f266af6bd22f4b5807b8025", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(1868u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Conditional, "skill:5d352be5558b81140fe3c58da", "c56338bdcf55c2d25c9fe7a9e757b154d973426d18e024d5929a098da8ada708", 6, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(1870u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5d352be5558b81140fe3c58fa", "2a976044f59997f6e81af4b91b5ff5b29ea0c32976e847f372dc82da9f5b4656", 3, false, false, false, false, false, false, new ContinuationRefund[1]
			{
				new ContinuationRefund(ContinuationRefundScope.Specific, 3, 3, 1869u)
			}),
			new ContinuationDefinition(1876u, 6, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5d352be5558b81140fe3c595a", "9b83554ea4c5f11f594d939ba28b7113808b7afb67d3155579b7f521237c88ae", 6, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(1878u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Continue, "skill:5d352be5558b81140fe3c597a", "2291c16205715c03e766ce55779e7f1866f6b220fdf76f053429d6a195c1a188", 3, false, false, false, false, false, true, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(1883u, 3, false, ContinuationTimingBasis.NaturalWindow, ContinuationDecision.Unknown, "skill:5d352be5558b81140fe3c59ca", "dcabf813af93653459febe630d0b78fe2e4c0ba1fdcae79afa0717d946a48a72", 3, false, false, false, false, false, false, new ContinuationRefund[1]
			{
				new ContinuationRefund(ContinuationRefundScope.Self, 2)
			}),
			new ContinuationDefinition(1885u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5d352be5558b81140fe3c59ea", "e0723bbddc68a7dfa315e6bc59fe6bc2b99ddc906c3f651b277d8f4c1b6e79e5", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(1890u, 5, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5d352be5558b81140fe3c5a3a", "b2252e454564e96da01903a207057b7be58864949dd0e0e07b9854ddce30ba7d", 5, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(1895u, 4, false, ContinuationTimingBasis.NaturalWindow, ContinuationDecision.Unknown, "skill:5d3916abb24f8c0cf51f7d87a", "ffa4b7d869cd7e53b4af3b5568f74b8447cc565e67ccaec2c7e19dc3555a32cc", 4, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(1901u, 2, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5d4106c0fe2db15bda2acac3a", "28430e5d69970ff51cfe743526b0e2b9820dd69169ad629274d2a3c09b15f1d5", 2, false, false, false, false, false, false, new ContinuationRefund[1]
			{
				new ContinuationRefund(ContinuationRefundScope.FirstSlot, 2, 2)
			}),
			new ContinuationDefinition(1903u, 2, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5d4b919f9ba3934b37f4b0c2a", "9ba2b8175122ccea459831d1fb2531139c4539adcd1d1651e358af05c8313205", 2, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(1909u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5d54cefb8b5aee02c2c09e49a", "e6576727e060db4558bafdfa13b954a2e5f3bacbec4355d366ee4f0ceaa92c87", 4, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(1912u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5d4a3db44f87eb633bd35690a", "e696b2260248ff9a72c5d4ea463d19f999e30ba9f38490a5dc49e1752b986e6b", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(1915u, 2, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5d4d29565f513561cee7bb87a", "a9937e2d6628b2507eaa5b70a7373530d9b448fa63c59d7fd5c46c16df861e18", 2, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(1936u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5d687b968b140427332a827ca", "9209a97e097f713fd2bbeae4e60e160d6afa0af078729530ed7700ada15fb8f1", 4, false, false, false, false, false, false, new ContinuationRefund[1]
			{
				new ContinuationRefund(ContinuationRefundScope.Specific, 3, 4, 1934u)
			}),
			new ContinuationDefinition(1938u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5d687ce5ee49222a00286356a", "780ca9fad4761e77a0c17472a45972c574aa558dc615926009118479bc5a482a", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(1959u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5d788af2207b2104a07fec8aa", "59732aaf12c4935f83b1a2c3f3dd2c98172d792f7fbae762abbfb3390c96f08f", 5, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(1960u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5d788b34b43df90807df9832a", "f9abb99d8965032d7326da8284e817904d1571984b53ad5aa669e63e57ee41f3", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(1964u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5d79dcec83d7f64430c6a16ca", "04445941835729d504d2b0869f627b1ead45dc09a584b80e9dd1fd82af0f0c23", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(1971u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5d81ca5fb56937703d6f9f3ba", "4c6698a362a7ff84bbb556d5b9a5513fb6717690dfae77a201add9c22a8bc6cc", 3, false, false, false, false, false, false, new ContinuationRefund[1]
			{
				new ContinuationRefund(ContinuationRefundScope.OtherSkill, 3, 3)
			}),
			new ContinuationDefinition(1983u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5d8af8e7ea9d7427e65f3a48a", "28d3d32f1c595ddd7b521a5d8074879fc9017945f5ed8c5a18bfe20a62b2b371", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(1987u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5d95a6adead6325f12483cf6a", "865d990f0cc7c922755501adc3f7956d00ccce22b98f9a6f8b44f5967be59afe", 3, false, false, false, false, false, false, new ContinuationRefund[1]
			{
				new ContinuationRefund(ContinuationRefundScope.OtherSkill, 2)
			}),
			new ContinuationDefinition(2002u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5dba6fcb74d6aa106ffa1f9ca", "889e2d74e7239b29f2db2baf8a51c82b05779a694bbc05b93e2a57c8f2b611b8", 3, false, false, false, false, false, false, new ContinuationRefund[1]
			{
				new ContinuationRefund(ContinuationRefundScope.OtherSkill, 2)
			}),
			new ContinuationDefinition(2005u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5dcb85c2c92c774891a1f476a", "1b6d16b26a64de8dd919295d61ea5de50b1b6a4f587c39a87c1429c376e0ecd6", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2010u, 2, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5dc25a612ff37e64f8589e77a", "eacce36846cc33618756caa974060392b7020207231f7a286edae688c706b2a1", 2, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2020u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5dd63e0fbf563b22656d8557a", "00dd3aa616ab2489114d5480a8521481d22f938480a67628a01e2b8e96f6bbd7", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2032u, 4, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5dd64007bf563b390960a3a9a", "45830a2d1b71ed21a167cb858b5b8cfcd44751faf3e2a7f0b14e046900cc1100", 4, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2041u, 5, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Continue, "skill:5de909720a825d38e1a5dbb9a", "cf507c166cdd0408207c4df4b56e9cd7294518bdc928c9d4d50822b8dd43a141", 5, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2045u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Continue, "skill:5ddf5593ca0da83cbd8d1f51a", "0a8754b6e82498277131c1a60f131a2f4daf807d0d8e16ddbbc48a9ca1fdedcd", 3, false, false, false, false, false, false, new ContinuationRefund[1]
			{
				new ContinuationRefund(ContinuationRefundScope.ElectricBench, 3, 3)
			}),
			new ContinuationDefinition(2048u, 0, false, ContinuationTimingBasis.SuccessfulHits, ContinuationDecision.Stop, "skill:5de8b877a87859311e729009a", "b5625599a4b1ba5f5abf641217904f8b8e265ba612a4cb185496fedc25a35e22", 6, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2065u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5dfcdcfc65e9ca586f7dafdda", "c163bdf549c3ab93cd471063b09aaaa8d3e52e4f77eb21f23fecf07b30d75ff6", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2075u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5df9cb3bd69d0e51bf452e3da", "59a58b6310bc860d9827e000e44200c838e16cec641f8485b3e3b789532b4454", 3, false, false, false, false, false, false, new ContinuationRefund[1]
			{
				new ContinuationRefund(ContinuationRefundScope.Self, 3, 3)
			}),
			new ContinuationDefinition(2079u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5e04376ddb5f384d8e51b363a", "eca1efd662be04282bedae462ef1cb1ea80349a30f11191f740cc26d38983e04", 3, false, false, false, false, false, false, new ContinuationRefund[1]
			{
				new ContinuationRefund(ContinuationRefundScope.OtherSkill, 3, 3)
			}),
			new ContinuationDefinition(2083u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Continue, "skill:5e18242bc686b231a1e866b0a", "d1141cf8a2bddfc3273f543cb57e7a8792caffbe8428a051986c58850cb3c953", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2090u, 6, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Continue, "skill:5e1824f0fb8b272cbfdf2d14a", "2ff3c64533c21e97394000d04b4a57ca7036eca33c1dc11c432136f77a8a3612", 6, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2103u, 5, false, ContinuationTimingBasis.NaturalWindow, ContinuationDecision.Unknown, "skill:5e1ff8b27bb5f426aba8faa9a", "e37eb524aaa5ccbd8432dde43b9422dad44a95a37b96e215b56e757853c07aff", 5, false, false, false, false, false, false, new ContinuationRefund[1]
			{
				new ContinuationRefund(ContinuationRefundScope.ExceptSkill, 2, 0, 2104u)
			}),
			new ContinuationDefinition(2106u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Continue, "skill:5e1ff6e47bb5f426aba8f9f6a", "08c45aa7f605db36241e67f30c2fceb120c8d726d33b88c2288ed86f96bb4b94", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2112u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5e4cc7e2c3c0ec320f7820e1a", "59b11d9f554244ba17ed1a84d0d142cf283167cf9f823f2051c55a1a0cbbcf9f", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2118u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5e4cc864c3c0ec320f78213ea", "bc59b2b868f71e3c36dcd0b1118082578933d378dfe26b4c1d5d568b9f7e07be", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2125u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5e55e382f7035f2df1cb2e9aa", "91cfc9a56da8acde03cdefe9fdb19aaa0b35e64936c3a721eddbbc6e6fe0da3d", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2135u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5e60c0940c08f72c5f1f18a5a", "d234a3e242bcc7df2214057af1c77d9f6783cab462782d902dc1e2cf45185c41", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2157u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5e7c1a96fc71c01a04fd41afa", "7c07865e2d30fc7b7d7500b4c9b7544ca586a9efbb8ae67df9b16046b05d7804", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2163u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5e85ae872896a1104fd939f8a", "5d1523514dd61c37dd3b5fc003c4e1acfc9d24829a526c1aff3308f4b5dbb431", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2181u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5e96bbab96653077c8d4d3b4a", "03604c7ac94357bb6286943d42b55b67db6cfd9adefa59c020fd1627f56c93e5", 3, false, false, false, false, false, false, new ContinuationRefund[1]
			{
				new ContinuationRefund(ContinuationRefundScope.FirstSlot, 2, 2)
			}),
			new ContinuationDefinition(2190u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Continue, "skill:5e9fd219ecad627cf62c12baa", "f362d4c78ce917ce489cda67fe88d8672f0f5f53135ef339026d8b87e9c09cbf", 3, false, false, false, false, false, false, new ContinuationRefund[1]
			{
				new ContinuationRefund(ContinuationRefundScope.OtherSkill, 3, 3)
			}),
			new ContinuationDefinition(2197u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5eaa3b6f70f69c6c8f94e6f7a", "4fb6c3bc8117ca66db747d280382228a81add0408b62b4017d9cdf8cb7189f39", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2207u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5ee08bb9cce1b15fb79a2583a", "575d1a081339a82df9f8bf88bf6cdc1f85312e1cd151bffa48df8b876ebb079c", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2221u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Continue, "skill:5ec49e7bd220dc0ed32172b2a", "3ff6ce88c0ab674a43320814aad97b1818701484e740f4ed21f4e1cec0ed4a63", 3, false, false, false, false, false, false, new ContinuationRefund[1]
			{
				new ContinuationRefund(ContinuationRefundScope.OtherSkill, 3, 3)
			}),
			new ContinuationDefinition(2231u, 4, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5ee1f87c1208400e8d41e73fa", "c4b3a74b8c22eceb2193418f8cba96fb6c156ab5e40d10a22082bd05c5721116", 4, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2252u, 2, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5ef3253b3ed04d165ccff59ea", "4aa79a039a56a7bd09cf2ddbf573c8436d92c0bb82bc85b90d617cf2c91cec92", 2, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2256u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Continue, "skill:5f06859b92d0030b2243a0faa", "fe314efc4b714c969295e7cc0343a527ab2f03c9a3fb246cd5084899b4ee2cc2", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2266u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5f2a21506a6c99033daddee9a", "65e2f1767a5708eb31d0ebd81b1ba8e25964c7b06b969249a4415196694a5157", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2275u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Continue, "skill:5f2230cdf22caa7cafc99014a", "b11585b99d8b0b8f8eacb4f6758fd31a0a5bbfef0edba4d917247f80c453e84d", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2279u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Continue, "skill:5f335775fc8b922c0852c526a", "fe5e9141b35f4c8c0b63b77e9c0c0151a4039525dd8434d83fe06ee5dad4da6f", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2297u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5f4f4d3db71b94084d932c2ca", "cb40144fb47b4c565357341b9b8ef989dcb9521bddb3e0a6f0821c461ef44668", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2312u, 5, false, ContinuationTimingBasis.NaturalWindow, ContinuationDecision.Unknown, "skill:5f6d69f500ba6f54be1ab573a", "21cbf76a081c6266a08bc111656b3302a446549797fd92020d6a9b321bd9a86a", 5, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2314u, 3, false, ContinuationTimingBasis.SuccessfulHits, ContinuationDecision.Stop, "skill:5f6d6ab65f63756997589e87a", "30ed4afa46659e0898f3e1123106aa0507de5b588f0b67fbd5091dfbcb6c1e40", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2316u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5f6d6b8a00ba6f6dbe1aaee6a", "033dd2c2560850bf359571f5f32f1e79dcb5af1095aa743441935dccf7de2ce2", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2322u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Continue, "skill:5f5844479a39ae5c85bcb015a", "797f8278fb7262a1682c96be1a24f3786b880cce0bb8878447a76a9a3a7430a0", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2326u, 2, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5f6185bf351f6b1b8a8b0f6da", "ec4e1e3aad8afe675bc7f259a558771a0385ffd30783617f04cda08f2ccdedb0", 2, false, false, false, false, false, false, new ContinuationRefund[1]
			{
				new ContinuationRefund(ContinuationRefundScope.Specific, 2, 0, 2324u)
			}),
			new ContinuationDefinition(2332u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Stop, "skill:5f62d5f208811a3dfe78bcd5a", "497bcd381ae3fe829d08984e36c1c51147eab54c735ad2bbd07193e20229e7c0", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2334u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Continue, "skill:5f6ae6fab4c51b7d47d4ea63a", "fd2e857a39166f16e1d1b77843e8db0215f6b2fb428608501f9902e775ed7afc", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2337u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5f6ae692b4c51b34bdd4e3b2a", "b682d2845d733f81b5181241f2945e9b958a3794699af9b531aad9fc10aadf68", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2342u, 6, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Stop, "skill:5f87b82b1e500a00ceb776eea", "951858e05522d13011808531e940ff2d6fc69af312793942beef0259fab4a17a", 6, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2353u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5f99033b81731d0d98a16944a", "287b168514e0090e074ea9e60b0e6ce2178f73d2fa5739c84a1f997c084fe86a", 3, false, false, false, false, false, false, new ContinuationRefund[1]
			{
				new ContinuationRefund(ContinuationRefundScope.Specific, 2, 0, 2354u)
			}),
			new ContinuationDefinition(2357u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5f9904ef172ddb7b2cf96d9fa", "a1b0b62a1ef5a7ad8b9a2de32e257cfb3be1661169b098706909457cb3780590", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2359u, 2, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5f9a29881d664a0350a1bff3a", "f1aad1f664c3cb4616aa95137a4a05fb4cdc53924140e2dec29a4d61cb8ce8ee", 2, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2360u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5f9a29bd1d664a0350a1bff4a", "a305960dd283d5ec60b95aeaeb3ca20a2d5d89f1aa8d2e67870163a73db95e3b", 4, false, false, false, false, false, false, new ContinuationRefund[1]
			{
				new ContinuationRefund(ContinuationRefundScope.Self, 2, 4)
			}),
			new ContinuationDefinition(2371u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5fad07fbe83712029513a579a", "9a1b65a811c517653830bc8ff3d99774df75e9ba6045357df24d50c340e0d165", 3, false, false, false, false, false, false, new ContinuationRefund[1]
			{
				new ContinuationRefund(ContinuationRefundScope.OtherSkill, 2)
			}),
			new ContinuationDefinition(2377u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5fab73a65eb03444c9db7419a", "800684d9fbd63258e76556b6e95b2b823c29c0ed0220a2b2fba30bb673f73a26", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2385u, 5, false, ContinuationTimingBasis.NaturalWindow, ContinuationDecision.Unknown, "skill:5fb5f750057acc309050573ca", "653dff5cc6d6a11d184e38ae11eca24bc956da00fe07ec2f876dfd12e4362369", 5, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2389u, 5, false, ContinuationTimingBasis.NaturalWindow, ContinuationDecision.Unknown, "skill:5fbf79e45573c00894da1f17a", "91ca857c4eb1345d617ba2f7976e7021593301456b3a574b98254fc2e96b0891", 5, false, true, true, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2396u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Continue, "skill:5fd1a6fe77e0ba0dadb47373a", "5222263c19aa6042e75564e78596edb54c119e0fd69b41599307ac1709aff7a3", 3, false, false, false, false, false, false, new ContinuationRefund[1]
			{
				new ContinuationRefund(ContinuationRefundScope.Self, 2)
			}),
			new ContinuationDefinition(2402u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5fc85df0949283036844ef69a", "53ae8f91f72b27b286b3f9f2b768e1389e1a6dce48762b944e831351927b0115", 3, false, false, false, false, false, false, new ContinuationRefund[1]
			{
				new ContinuationRefund(ContinuationRefundScope.FirstSlot, 2)
			}),
			new ContinuationDefinition(2414u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5fffb6271bae072b763a4033a", "2a4827cbbe075cf2591f6c2caf734e3cfe2f5454ac493085e4c58de85110df43", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2417u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Continue, "skill:5fe2ec34e3ad637f7023a5f4a", "38c43812af88c0b4ff8dede1fe186517c27b50f456f81dc956a3888ec818f6c3", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2431u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Stop, "skill:6008f3370221602d94816887a", "8943b4ae30dc3c9d27ff7ce89501891b8f08ddbe88e8a5f7eb23f1dfc5a09128", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2434u, 4, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:601a15389a435d0aa2976068a", "f1952219537373570ae7a30aed456df050680170abc6f5785473ff628e5969be", 4, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2439u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:6007e7164691cb10cddb30b5a", "0083460eb464a10142487523f1d2dddff33f9a1934857f0976d08bd931fe297d", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2443u, 5, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Conditional, "skill:6008f11998bace7e3d6f019ca", "e0395ac26b757efa0a68f2d99763dd2ecfa211b35cfae6020f2c3266780040e2", 5, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2451u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Continue, "skill:601a196f9a435d0096976c93a", "a212e614999be008e6e616ef54b19e392b04fd0e4ceebd9e550f1cb2dfd9f319", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2453u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:601ba63d8de7fe2f018d18dea", "ce8e27aab2dc5c177069e96e14227e108f3b7d7cf1ee8bd2e56305f41d5f7678", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2459u, 2, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:6035d04f84f4ed56e1190c2fa", "318f933125cd6f9b1eb6022a686c53a95da1050afd11c47d8a02eb1a38ec920e", 2, false, false, false, false, false, false, new ContinuationRefund[1]
			{
				new ContinuationRefund(ContinuationRefundScope.Self, 2, 2)
			}),
			new ContinuationDefinition(2463u, 3, false, ContinuationTimingBasis.NaturalWindow, ContinuationDecision.Unknown, "skill:6035d141e3e4b77e83dddf94a", "5665a9c797b5905a86557d7de274c4fde3149c859af7b6142bc91485c135505b", 3, false, false, false, true, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2473u, 4, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:603f495243b51e7f3ba31d30a", "cf9f16dd4412eecb1411171ef616ca25e24b67d94d0f762869b7184ef47a06d9", 4, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2477u, 4, false, ContinuationTimingBasis.NaturalWindow, ContinuationDecision.Unknown, "skill:605c376abc331f061a00b5c8a", "2c0e7650f9497bc74086b8b08473ad439c908c550efef6991eebc47125e757e5", 4, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2479u, 2, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:605c383c6ef5e471127b569ea", "c0fd565b5471baff4b0a039680db7003752c190a9e7aef8e98fa027f807d1c44", 2, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2482u, 5, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Stop, "skill:605405983f1e36547cc3f6dea", "f4320e3fc7f2ae6c2cb4eca4f8947eb6b7c89d89607b59eece2bd4e73b2e4168", 5, false, false, false, false, false, false, new ContinuationRefund[1]
			{
				new ContinuationRefund(ContinuationRefundScope.LightPeacockBench, 2)
			}),
			new ContinuationDefinition(2487u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:6051935480e5dd009f680f11a", "fe405e35cd27fc0e920dfb410b031079481385c04cb0035c9ac7b0fc5ea112eb", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2492u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:605ae99081f3bf48cb59ade5a", "fa4e734dea680a6a193a25a6ce0655f704bfafa315a28efc544bf2d7a3133eeb", 5, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2493u, 2, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:605ae9cb81f3bf20ab59c695a", "7711dc90b826cf61ccb3d6239a66e9138be9cc3e4e32ca48153dae511d421bb7", 2, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2496u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:605ae81081f3bf21f369e798a", "6f38b152ac99691179096156fe564c9602185611bdde9af39a187cdf0244e8e1", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2503u, 2, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Continue, "skill:6065a2c71ccc02029cdfb796a", "cba4e7f0b07f701f667a6999a421a75239716edec5fdf97ae7e53a143769c479", 2, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2506u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:606d6be8cc81154593880f04a", "f53fa85fb63e61269b3e10732da2330c506506f7926447076eb0051e9d4e1e2e", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2519u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:60801b4977d060554066f213a", "222eee3c6819e354f17c0875e2fcd09c3138743819c8ce380ef6f50b167ed096", 3, false, false, false, false, false, false, new ContinuationRefund[1]
			{
				new ContinuationRefund(ContinuationRefundScope.OtherSkill, 2, 2)
			}),
			new ContinuationDefinition(2521u, 5, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:6081341b53ea694e3fef8e38a", "0c7bd8c4ebe771c281e2219d279bae82aa41a937e815160bdf249285952ed44e", 5, false, false, false, false, false, false, new ContinuationRefund[1]
			{
				new ContinuationRefund(ContinuationRefundScope.OtherSkill, 3, 5)
			}),
			new ContinuationDefinition(2527u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:608a5a34d753aa0466468455a", "f0ada9f0f0d734c3158d95e7a40cbcba874f8f7cf0908ec9669626a46c24f9cf", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2552u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:60a5ddf3d17bc733ba96f262a", "42b46995e61c4e07c4b76f88808ac93dbc8ab9fe016fdb0aeadb6d2f360530e2", 3, false, false, false, false, false, false, new ContinuationRefund[1]
			{
				new ContinuationRefund(ContinuationRefundScope.CurrentAction, 2)
			}),
			new ContinuationDefinition(2554u, 4, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:60af94b0e4febe1b305acce1a", "859a40b953feaaa370e5088665a0ad2b05bc199531718eb881e281c08308b1ed", 4, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2568u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Continue, "skill:60dc0fcd3053d35e21b79b0ba", "350bdfe52e489f3268430b81ae0a44402e1217ada0264e01315ec8521102334f", 3, false, false, false, false, false, false, new ContinuationRefund[1]
			{
				new ContinuationRefund(ContinuationRefundScope.OtherSkill, 3, 3)
			}),
			new ContinuationDefinition(2572u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Continue, "skill:60dd43aa48bef036d96d325ca", "3249b345bb5f72191b92b0f0e24b6345a9db24c8651e0c179511fcca1ca6ac3e", 3, false, false, false, false, false, false, new ContinuationRefund[2]
			{
				new ContinuationRefund(ContinuationRefundScope.Specific, 2, 0, 2570u),
				new ContinuationRefund(ContinuationRefundScope.PreviousExceptFlight, 2)
			}),
			new ContinuationDefinition(2589u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:60f8f00e01cda369d0f2ad4aa", "cc43b3ba5fd83291f4fd27c73c66b586b56ec98cbf1f2452a3610c4995fd6ef0", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2594u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Continue, "skill:60f7dc934c32b6483224b5afa", "8933c1801cd70078d68b490e384354cea9cf7606eb68dd329a3717acddf9dcd7", 3, false, false, false, false, false, false, new ContinuationRefund[1]
			{
				new ContinuationRefund(ContinuationRefundScope.OtherSkill, 3, 3)
			}),
			new ContinuationDefinition(2601u, 2, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Stop, "skill:611c9a20b6419b3e5dbc30a5a", "b9a3dcf7f62f89236cc8f9f058b71449da7e6a2a2952eb0b4d9d35f194f7a6a9", 2, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2621u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:6141ad2bbfdc544371518fdfa", "01103728595da91bcc9e920a4d99dd3d8693c8c50c1753f1d089dfbed3899815", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2624u, 2, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:614c53d0b227b522025a2652a", "dc1b264d86a2b2b7917b07a01aae2c6a5c97c1bb655a049efeec7b2da9f3c2e8", 2, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2628u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Continue, "skill:61680c6e87c07b0e515dd3bba", "8912034d3319164aeddff7504a0630fc9a4762df0114a8a13198cada9f58b8e0", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2632u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:614aeaadcf96d662d319ea7fa", "049e375498109f5f3f12ab2ea1f096d83badbb579a8558988285d75c2211d700", 3, false, false, false, false, false, false, new ContinuationRefund[1]
			{
				new ContinuationRefund(ContinuationRefundScope.OtherSkill, 2, 2)
			}),
			new ContinuationDefinition(2638u, 2, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:616f96b58570051dec756380a", "a9d9bcebb5cfe922c12f47f70d20d37d7d0d73ecb5962319735d5ba4c0af11ab", 2, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2639u, 2, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:616f971b8570051ff40cb9d4a", "db801a2b6fcfdae7ecaf937284d791c1b95b8d0acc5d0fdb353f6d078c74f111", 2, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2640u, 2, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:616f9763e3ad634700975680a", "aafc267dd7efb56437464483687d202d4e641166e56c6cf2891281a86ea0ebec", 2, false, false, false, false, false, false, new ContinuationRefund[1]
			{
				new ContinuationRefund(ContinuationRefundScope.CurrentOrPrevious, 2)
			}),
			new ContinuationDefinition(2644u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:617a11f29f8f9469a0a3696ba", "abe0f5ce10f6e03948574b619d7a8fa1ed11799fe0a52a7881bff1af88356284", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2654u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Continue, "skill:618b544dbe8c8903bef5c490a", "187490e18773493ce16258d76cf5b2639793cf0948a0ea943f4b009eea886d2d", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2662u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Continue, "skill:61946ffcab9dd6340902662fa", "4ec594a92787dde8dccd8e5873277132661c85fb0b9f872e05ce6e8891114d28", 3, false, false, false, false, false, false, new ContinuationRefund[1]
			{
				new ContinuationRefund(ContinuationRefundScope.OtherSkill, 3, 3)
			}),
			new ContinuationDefinition(2683u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Continue, "skill:61e91238d866872fb023eeb7a", "c95b2bb6af0b5d6fa046ceda8cc8492ba29c289cc0a7c9f3e560cd9406c82cc3", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2688u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:61baa119cc6ddf1c5b563619a", "af76ba34612b52481a501ee7cd65cedb11e911a36c3734a071d45b7c778b681f", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2691u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:61d5043cf19c5b0864e11ffda", "aabe39a318562a00ba9f774349f042c96fe1a9847844a9a5684cc1e25a08ec51", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2697u, 2, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Continue, "skill:61cbc94739e6de4423ffff23a", "0e75034adba1800bc4b01301f6ae8e8e9283117e6ba8bd37dee7cf374a1936fc", 2, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2721u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:620c9cdc8e5021bdc7e23682a", "96e9e43f6423d871b419c0c2f85d56ea7813b3333cdf0424f38495adde0380a3", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2733u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:6243c303a2bdfb1ffa567f52a", "2d93c20b6aa0a21f7f37d658c2599ed7389fd52307559cc0b8d49459bd6d5cba", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2758u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Continue, "skill:6220249f7bda63009bab9ab7a", "91b4c0058154d2475a388ee5b2bc280a8e1eb9da8ad40bdcce9313f77db25dba", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2767u, 2, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Continue, "skill:6243c660a2bdfb1ff302dde6a", "643a6512ac8019c4bead438dc5052178b7a91a63b5c16e1be51bd64cb2b4cfe9", 2, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2783u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:6215a279c4c89d1101c9d3eba", "e3cc80e8b38f867fa57752348124051252bbbf23dde9fce57e3824c1db97dab6", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2788u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Continue, "skill:6220251e7bda630099ab7546a", "4d40aefecff9642527b196e017f95ecb27e75192daf5c30bebf98f497f351f91", 3, false, false, false, false, false, false, new ContinuationRefund[1]
			{
				new ContinuationRefund(ContinuationRefundScope.OtherSkill, 2, 2)
			}),
			new ContinuationDefinition(2797u, 4, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Continue, "skill:623befca096f2c7ed4a4cc1ba", "6adc5d8d035f225810da9546827d9422421ac3aa9326ac76a335b834da66c8ca", 4, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2816u, 2, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Stop, "skill:6243c998a2bdfb1ff302def0a", "3914d5cf5d01ff6c76ccfee4623bdd2e4e9b3adba09c2e776daa9e31ee0e4d44", 2, false, false, false, false, false, true, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2817u, 3, false, ContinuationTimingBasis.NaturalWindow, ContinuationDecision.Unknown, "skill:6243c9c2a2bdfb1ffa568120a", "ac0ba8d2be626bb0076b3509b6c25e91b7f0334fbc70f6184ce57f903e05bdfa", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2830u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:6243c161a2bdfb1ff302dcaca", "fc65e7eb22805d4dc6191e29904fc1f2ed4759c8a85a11000face9544a1cd190", 3, false, false, false, false, false, false, new ContinuationRefund[1]
			{
				new ContinuationRefund(ContinuationRefundScope.OtherSkill, 3, 3)
			}),
			new ContinuationDefinition(2834u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:624e7140909ca3020059d350a", "6f06ef68224fe0569259afdf4f8444ca33a9ddf00773d325b89a1b4f5e7db9ca", 3, false, false, false, false, false, false, new ContinuationRefund[1]
			{
				new ContinuationRefund(ContinuationRefundScope.OtherSkill, 3, 3)
			}),
			new ContinuationDefinition(2835u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:6243c8d3a2bdfb1ff302dea1a", "6b645612f547d24c5969c32dd6869066e853b8dddbc00b7175a7247952c9f151", 5, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2847u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Continue, "skill:b47ffc57625fefa8008a228211537325a", "f1261b071de2bcebc1cbeab0bd67c70527be5372a374e988944a7a6661a34715", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2854u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:16db756f62844e6e0339ec23722e5b80a", "5be11ba4e784c768b5cc6b1fa4dcdc048b7919e50493ae94bb30b132bc2e97db", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2856u, 2, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:0a4ec1f962a1d0560999992332078618a", "d6fbc6d848e2efa809f45cb37245075c50aafc3b940905887fc876fcd7d26ce0", 2, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2860u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:0a4ec1f962f38f7618f3f94a56ff700ca", "a76eaecc62d4a95f6975e40d276c846abd57865b16dca8f3d9bd5f39d7b2e4eb", 2, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2863u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:16db756f628d88b0046cf177053a4416a", "4b4b39023b180360cd18c909d2ae5b6dc6e99a1c91d3d2cb71f7eacbab873646", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2865u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:b69f67c062bbb23a091bb9ba0cd6a28fa", "4a383d85d4b173bc18b14646185233cc1687b9c407c6026d0ddb5979cdb2e3c6", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2867u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:0a4ec1f962bc5f5c0d87734957c5c6fda", "2ba1dad261125d431633b3b0989e30679eab865d2ed12f80b08ea2602687fd9b", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2876u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:058dfefe6296bd9b069b6ecd13f47a34a", "9534229de6b686f81fd5014bf62719b7eb86636df5155a151a163e7b276ad6c8", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2880u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:b69f67c0628ed9dc049e725835bafadea", "d0661a5d0f61715ba7d411dfe951e056d40942f495c4a121ba4e5b69b64eb635", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2883u, 2, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:0a4ec1f962b284c80bebcf5c41f8a518a", "e1052070b4a74ed878b3a79d26279b4c1fc05da33cb8cd01c03696c0cf1c8677", 2, false, false, false, false, false, false, new ContinuationRefund[1]
			{
				new ContinuationRefund(ContinuationRefundScope.OtherSkill, 2, 2)
			}),
			new ContinuationDefinition(2889u, 2, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:8f75309d62c5709a0bf8eefa142b9c77a", "e1579c7db918a208f1ecc6bcbc30d09e202f4be4df278c8eb66885782a3d9d96", 2, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2899u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Continue, "skill:63b66f10cc1ef30001b13486a", "df7d812f84c2fac97e697de5165acf86298e67a906efd0280645dc880234d928", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2908u, 2, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:0a4ec1f962fdaa4c1a1603d26e7358b6a", "ffd68dfb6597ac9688506ecbe08f200aa6deba4b21f1f1abe65a89b959a82d1e", 2, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2911u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:8f75309d62c63d500c0b4e426929c86ea", "ec54ef5988f7ed5d4792d6a89f38c95498e447ea1fb57371d5618ad53346f2ec", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2923u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:0ab5303b62e20e65109a47c16f787170a", "bbcd4f292832403598b3fa9e1d306750be74117a1717795b8cb17aa5996a504e", 4, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2925u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:ca780ad562eb76430f18a6ab52b7d2a2a", "464f2384e285ac1d9d4d4a8f9dd8a955dece2e5e61b36e828d0031bdfbf0bbdb", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2927u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Continue, "skill:a7f54ea26334f2ee005c8221729714eba", "46389c13ef778cd78d61a975a665b3726ab652dabb7cfcf2cf70e28a1a58fdf6", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2935u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:f6e08a6463058e09145a5db26e9ce193a", "71997fc2b03bd62c9402db05e11174ec78d04dde822eb83a31aaa318b97166e4", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2940u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:68b8b3cd632c4e3c003cb6f96923d961a", "a14f66a85b52758c4f3def5699bcd3337600f80c41c70c217b9d61afb5528366", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2943u, 2, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:5a845e43632aeca500288ecb7dd6be2ca", "4a1248a9909ef495058a0d6defc1ff6a9bd75bbabb89f351b536fc50b08f7744", 2, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2947u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:1bf4b56e63229b52000412117cd13ffca", "45817a7d35f470bac0caa473a08d4ea5a376bf0ec2f359f411c2dda2f00d74a4", 0, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2950u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Continue, "skill:14bec23b63342eba0046aac14d921bb5a", "8b46dbd0cf5c3247992c779c4853d3747dc3db47b55dd1e92802d25a79fc5d1b", 2, false, false, false, false, false, false, new ContinuationRefund[1]
			{
				new ContinuationRefund(ContinuationRefundScope.OwnSkillMiss, 2, 2)
			}),
			new ContinuationDefinition(2960u, 2, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Continue, "skill:5a69cbba634f65cd00c295e561086a8ea", "1063551b8874485f61f8c69a175c8c7081c2971445e6d6bc146f172e8e78528b", 2, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2965u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:3d058b9e632c4cc00035bbc515928c73a", "5d73c1b8dd538a0e156bc6fcc8e45ebd93058c41aff4180ffafaef81c9b6f9b6", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2968u, 2, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Continue, "skill:eda7dd506358a7c200350aa66fca6590a", "5cbabe49e634a999427fad4e3085d102f2cb4ff7b4d4517a12c21858326ee330", 2, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(2991u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Continue, "skill:63760db7d4fe2f000104bf55a", "39fd9c8f17ad39ab9f85d6eb9de3a69d7612f61ac33cbd96e79bbe30ca85662b", 3, false, false, false, false, false, false, new ContinuationRefund[1]
			{
				new ContinuationRefund(ContinuationRefundScope.Self, 3, 3)
			}),
			new ContinuationDefinition(2997u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:639a887426e8170001f9c579a", "76a00ccddc0be1a3f9b7db7bb65858540b3ed80ab8ab70d1fa52098e3fe61522", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3001u, 5, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:6391735a9be4870001e263c2a", "5284466d816e70b2d3ae873c6c911301a8f676230d50024b32840915435dc9eb", 5, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3026u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:6448c2a5e766bb0085651591a", "580300dc958da02fe6c0982f082b6435127db58db7ef81daebc00088f928907e", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3028u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:645b2175e1a35c371bc3a3e8a", "7c79a2647f95dc1c60b066c8bbd447dc59218dc6c842ad72a8c906fdd56b0df0", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3030u, 4, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:6465b3500c801ca8788951a6a", "eaa757e0ee622f1bf3f34b4b380483e1105be1de7f4d097799931892cec407d7", 4, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3034u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:650a67eda7c432baa0db64dea", "0defd939f5773d1e349501e1a01e741263b5d9c3a55984c223319006f5d8f03d", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3038u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:650a68be8b0da41af095a37ea", "1e520a2b762f9fb2798f5c338a38341dcb174872656b62f6dbee5d4537182ca0", 3, false, false, false, false, false, false, new ContinuationRefund[1]
			{
				new ContinuationRefund(ContinuationRefundScope.CurrentAction, 2, 2)
			}),
			new ContinuationDefinition(3065u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:650a7b00652341bd643d3b8aa", "6ff52888503bdcf54aa8ff7b72fa1cd7a4f942888e7bd00f10bbcc54e9b7f7af", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3089u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:650a803599c62465434010aca", "77b0dc5cf7f4cf0707cd39af5d17c062f1a28a8d323633593c24d3d3bce9b64d", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3104u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:6492afbdf43e6001c14d3b28a", "2540bcc2de02549064b4f67860f6ea477cc6a107ccdf743d2b61575469df4cf3", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3120u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:64378c2af5cf3a3e09e9b2b7a", "bf533923a0264097141eb7e7fb1bb83dfd81f86c24f17e870c9c6e230fd79948", 0, false, false, false, false, false, false, new ContinuationRefund[1]
			{
				new ContinuationRefund(ContinuationRefundScope.OwnSkill, 3, 0, 0u, true)
			}),
			new ContinuationDefinition(3122u, 2, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:645b212709e2989198a41779a", "fa1c578d589522c3d31cfa15a829bdec0e866247bd262df51caa31b9eb9ae8d1", 2, false, false, false, false, false, false, new ContinuationRefund[1]
			{
				new ContinuationRefund(ContinuationRefundScope.Self, 2, 2)
			}),
			new ContinuationDefinition(3125u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:644a441128064a7587c2f50ba", "5d9214500c8c64b76f031c4e84d019777995c579c082ce18945daa4385aba5b8", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3135u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:64534eb5e1a35c371bdc2173a", "7d034b63531b21867d4f8f4ba0140767932410be0bbf4533b5a9af027d6db774", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3138u, 2, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:648164c1f5cf3a3d2846d84ca", "10ef0430f23cc16ba526f260e29323616fd27819746948f2141290b072308323", 2, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3143u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:64780769f5cf3a3d280d3304a", "50f3a70140cb23639bd27fe54a050d1942555254e90cac5ff940b65f34dbffab", 3, false, false, false, false, false, false, new ContinuationRefund[1]
			{
				new ContinuationRefund(ContinuationRefundScope.Self, 2)
			}),
			new ContinuationDefinition(3149u, 2, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Continue, "skill:649cf23709e298c7900927b5a", "c01d7da07f9b1cc5cbe092ca2b9a7b4c8a6ac9cdd736b4882c507dc911a836b9", 2, false, false, false, false, false, false, new ContinuationRefund[1]
			{
				new ContinuationRefund(ContinuationRefundScope.OtherSkill, 2, 2)
			}),
			new ContinuationDefinition(3170u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:64a6b91d28064ab1e8d01779a", "69f36aab8772ca168210b8d952b9776f14df4d33884a7d6fd4f8198953b76d8f", 0, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3174u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:64b74a35fe975fba5ac815a7a", "1cbb3366516f9a9c3c6cbc28abbae2ab0232941d84c038f3e5c37941631ba300", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3177u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:649c47540c801c4baaba74dda", "61b4be7d06987484fef8c04e64a6bf1f4ba7498abc11df8f7dfd6892e0d699b8", 3, false, false, false, false, false, false, new ContinuationRefund[1]
			{
				new ContinuationRefund(ContinuationRefundScope.Self, 2)
			}),
			new ContinuationDefinition(3181u, 2, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:64ae6dd499c6242cef5be892a", "acf7c2da9e79dcdec0f6eb260ae1f7560bf950a78820f9f740b8a0fa10d27833", 2, false, false, false, false, false, false, new ContinuationRefund[1]
			{
				new ContinuationRefund(ContinuationRefundScope.Specific, 2, 2, 3183u)
			}),
			new ContinuationDefinition(3185u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:64c1d8c9e0ec19bea19e90eaa", "d63205b0010ce29bfbac05ff9f68e6565cb33195366d0c21561d2903312dc1b3", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3188u, 4, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:64c1d9c6a09a9bd68b8dae4ea", "1be7f22922efc7934772d43172914ae9031fe37c2975f35b1d03832657b6e11b", 4, false, false, false, false, false, false, new ContinuationRefund[1]
			{
				new ContinuationRefund(ContinuationRefundScope.OtherSkill, 2, 3)
			}),
			new ContinuationDefinition(3205u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:6513c24a21821b97c6e36123a", "90869a53fca5e65136d78fa1a5c8c52f19acdba161eb8ea71053d1b81f9426ff", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3218u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Stop, "skill:6513c405a09a9bd1a477ed17a", "03f27ae45c6237c49d5f6307cfa691f90f0a3c1e88244430167ec506a6069a61", 4, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3226u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:65967eb8862066f18a602c38a", "4c8f251c4d53209cad935a42b445634e1901c133bb656a1ac192154926220203", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3242u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Conditional, "skill:654317bd55b3373a7f8d4292a", "146c08406fcb60bad06cd3aa6613a37df1753722efa0fc71f4bd077bc7ba14d1", 2, false, false, false, false, false, false, new ContinuationRefund[1]
			{
				new ContinuationRefund(ContinuationRefundScope.Specific, 2, 0, 3240u)
			}),
			new ContinuationDefinition(3246u, 2, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:655494679755e3e35fe92ae0a", "3757d2df6d26289fb6ae0c892fd2e61bc67050564df74cb92741cafe5d3133ae", 2, false, false, false, false, false, false, new ContinuationRefund[1]
			{
				new ContinuationRefund(ContinuationRefundScope.EitherActive, 2, 2)
			}),
			new ContinuationDefinition(3252u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Stop, "skill:6566c7ac6e5d2d335a6496dfa", "eec8da93986a35c8dfd19d0d8844da17579df7879a7c58ef45b86a5e351470d2", 3, false, false, false, false, false, false, new ContinuationRefund[1]
			{
				new ContinuationRefund(ContinuationRefundScope.Specific, 2, 0, 3251u)
			}),
			new ContinuationDefinition(3255u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:6566c881a7c432f41702ed30a", "cc71bb3a7cd5da2f03d1a525661fc95c5eb4682fd09de72815a5ff808c7a6ce3", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3268u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:65a92125a09a9b12d73af954a", "a495a4bc7ed9afe9a9e01a621ea1f8324650456905f542499c11657ce34e0d75", 5, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3271u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:65a92150466d41f5857dd659a", "aa510409170ef5003ee2ba7fd88947e20396b3a81bbf256cff2450a80ba426c3", 3, false, false, false, false, false, false, new ContinuationRefund[1]
			{
				new ContinuationRefund(ContinuationRefundScope.Self, 2)
			}),
			new ContinuationDefinition(3296u, 0, false, ContinuationTimingBasis.NaturalWindow, ContinuationDecision.Unknown, "skill:65827e59a7c432f417846580a", "a7b1df1f49140f063a848238c2da03bc70099102a0a6b0f9d515a8bcd814caa9", 6, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3304u, 2, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:658bc8efa7c432e4a3e40c99a", "54b339fc7ec8e7bdc5e1d5b16cb303297759d01ea949c50fd817620387d01277", 2, false, false, false, false, false, false, new ContinuationRefund[1]
			{
				new ContinuationRefund(ContinuationRefundScope.Self, 2, 2)
			}),
			new ContinuationDefinition(3310u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:65967d9e337a9f439440d173a", "55db8c5c9d38cf63fa28b0e2c1a98137668ec46f5fc211d0f0c0b4ce35cd9b83", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3316u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:65d6e771189f86e370303d1da", "25e29430bc218fbd29202dd99ad47a4a77f11c3b317e7cb70d67d1f7d8328d41", 5, false, false, false, false, false, false, new ContinuationRefund[1]
			{
				new ContinuationRefund(ContinuationRefundScope.CurrentAction, 2)
			}),
			new ContinuationDefinition(3317u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:65d6c5a0bd022087df69c024a", "ed5115acd12c680f7f3efa6f8df4fc1fc28112846a1aca01c9b51434f93a62cd", 2, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3333u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:65dffba7a7c432936b2382c9a", "f4a6cf818b95c40339ab88d7e051060448b2d330df72127f113b687deb8a73d0", 3, false, false, false, false, false, false, new ContinuationRefund[1]
			{
				new ContinuationRefund(ContinuationRefundScope.Self, 2)
			}),
			new ContinuationDefinition(3340u, 2, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Continue, "skill:65f2839a8b0da4a4e430df3ba", "fc7130e2f991485cfd00d0ad7c10cc6b6f5bec772b4076640cd47a6709ac284f", 2, false, false, false, false, false, false, new ContinuationRefund[1]
			{
				new ContinuationRefund(ContinuationRefundScope.OtherSkill, 2, 2)
			}),
			new ContinuationDefinition(3347u, 5, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:66211784466d41f585704833a", "394bbe4123fc1e9027b3ecc1115b8730c4660131dfffa18b5ce61447a080ae33", 5, false, false, false, false, false, false, new ContinuationRefund[1]
			{
				new ContinuationRefund(ContinuationRefundScope.OtherSkill, 5, 5)
			}),
			new ContinuationDefinition(3351u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:66040cbc189f861ff7531a5fa", "e81805b8f1cd018f57cf585b919491483e799e5037d881a7835539dea5872e4a", 4, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3356u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Continue, "skill:660d1d4a6e5d2ddb51359efda", "39161e88212b78efb95007a4a4f87d38014b5142b676ca0fda1cb15ab5391a24", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3366u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:663c8125c3b5c96502c18084a", "ef56f3b0540a0d834020a0a3e15ab5b803b6463fa3f83b185ae184ff439b11d6", 5, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3376u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:6645bcd0b9fb2360b0e9f2a2a", "8fa5621a623db906d66d7e667dab692c237ef5791b0ba440eb9fe0dc7befa486", 3, false, false, false, false, false, false, new ContinuationRefund[1]
			{
				new ContinuationRefund(ContinuationRefundScope.OtherSkill, 3, 3)
			}),
			new ContinuationDefinition(3386u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Continue, "skill:667d0b74a09a9b12d781be99a", "47b002ca95208206432b86bf295f876ee99730b18e32da45b94fd5ce3819805d", 4, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3390u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:663c82be21821b6d2b9b5f4aa", "d3810e16e4abd43c3db1d0d782b3fb8767030d4acfcfc2c301d70c697b3ebc9f", 2, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3398u, 0, false, ContinuationTimingBasis.Unknown, ContinuationDecision.Unknown, "skill:667d0c2fee97ef5896d9679aa", "9f5c54604d811026b504ab6b97f90e7e0d0476525e8067f1949e2d1164e4fd56", 0, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3399u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Stop, "skill:667d0c7aee97ef5896d972e8a", "a2759e5068a211074c9ec62a00781c960907589157cffba9912cf49e8f8bfdf0", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3403u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:667bd508fe975f7440273b7fa", "5b9201a05673dcd6a72cf0c90c15af643456e296a87560f1741b09c19a160109", 3, false, false, false, false, false, false, new ContinuationRefund[1]
			{
				new ContinuationRefund(ContinuationRefundScope.CurrentPower, 3, 3)
			}),
			new ContinuationDefinition(3409u, 2, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:667bd65e466d41f5859c490da", "2662881e840b466f0c2b15594f6bd4b091db623a8f72f1af8b76486a9486755c", 2, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3413u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:66864a5e3d029c65e99fd5d3a", "e337b6b09fd6dd5171d3414a8c612e506519022a59a74c64c05dc5492776da6b", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3415u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:66a23a326e5d2d2a679c96fda", "d29d433b2cf4712d885f364c348e065a408fee1e3df3694643bb87ffa8771da0", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3419u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:66ab37a855b337776f4f3cd4a", "21e7f8787f642481147e79f557500d3697cde12b187d136fb66361d27accb7b9", 0, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3425u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:66ab3a3621821b4304f83369a", "ea2d2a1aef2d1e162537f8c5f86a1a2b01086a1f3569c057d3e163c8fd031c77", 2, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3432u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:66bdcdffa7c432be30d67494a", "3dd0b85df67a4df0a45f752f526aea7b2b3fe86afa1ea49f6130595f2bd850c3", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3443u, 2, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:66e29dd0ee97ef02f0dfad0ca", "c09360eed86e52b5dc2092b243ade4bf7d41175ef28cfd3103075f17a0e0bf0e", 2, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3448u, 0, false, ContinuationTimingBasis.NaturalWindow, ContinuationDecision.Unknown, "skill:66f50c8999c624e44fc795dca", "4e1e316a87a18bb42f5ddd6cdb316146e930be82638b0ff08cb31324b0cdc1e1", 6, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3455u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:66f50c212139290eed896783a", "38ca54b9f1dc76432351dd58d6e8658dc12e5b0456ea4b017986bdb0c6c1db38", 0, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3464u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:67233fe1b9fb2347e863db07a", "25fbdb8d81d660c69f94e4681fcac548fee5a4cbedde256bea01fbc7a3ba726a", 3, false, false, false, false, false, false, new ContinuationRefund[1]
			{
				new ContinuationRefund(ContinuationRefundScope.Self, 2)
			}),
			new ContinuationDefinition(3469u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Stop, "skill:672340c9ee97ef02f0f06124a", "375b4c57e09b710dfa7155eaed2de99283ef0b65526f76b7e217c5b1b529d3fe", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3470u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:6722477ace5ec9aad55d0904a", "6b43345e135ca660d79706692be3d578d09f9d3a86d880bf5747b86b6850c546", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3471u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Stop, "skill:6722485ff08210abab5a44b4a", "e0e11c1dcf239fbd09b518fcf48bd2db0c6541fc00057426a5abac4ccd311a37", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3475u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Stop, "skill:671a0d827ae7081fd9733e18a", "ec7d3d299f26a6737d1090a5d58dcfb8dbb6a523b6badfe27dec435054611980", 2, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3478u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:675a950be0ec19662c46faa1a", "2ab3a09f80b09b8145ae733121620a6c79af4754139df3312537fbd77ce2b136", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3481u, 4, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:6747eca1a7c432506087a36aa", "21d6fee19c93d4c9b76575429668264da7ffe18a86ee07bd0680d9de754d8bc6", 4, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3486u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:6773c2e9a09a9be4be3a3588a", "9af59227332842b77aa57b895515b5cd03c7e695e3dd39b99310dcf5c13c243f", 2, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3487u, 4, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:6773c418a7c43229e583f100a", "8380d9bfc7dbb032f8c893905b98a417860af1af571914eb1a6882b8304aa66b", 4, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3491u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:677e45ea4b9247cc12e49833a", "d7838fb9d3e9e8ff3c1518dd70400b67e32e3ca882d1888dd60451bfc8b84c4a", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3496u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:6774fdc73d029c4584445f3ba", "664f1a181c169c919e5cb33a74be008483ff482d28b9ddbf4a799d78b8d6e36b", 3, false, false, false, false, false, false, new ContinuationRefund[1]
			{
				new ContinuationRefund(ContinuationRefundScope.OtherSkill, 2)
			}),
			new ContinuationDefinition(3500u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:6773ed22a09a9be4be3f2a93a", "1e2f79d18530f593e1154e6eb08bdc5fa9cb74e6f544f5d41a52915f77625da7", 5, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3515u, 2, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Continue, "skill:6773d74d99c62475079b5a5ea", "d2398e8a461fd9bd9f09f7e2c02e533548a8fa90fce2126684d2d494493a0bd5", 2, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3537u, 6, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:6773b5eebd0220e817d9e801a", "13cda4c8402bd04c8c126059a3269ace277100378d28cea1baefee3e5024d206", 6, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3543u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:6773ba45e0ec1956a98dbf06a", "67262e1b969da3cbd914cbb34601ee9429dd89ed2dc42b667b84f721d3be0441", 2, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3552u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:6773e428337a9fe68bf2665ca", "eaa6857fc2287d4e7dbada77b1634ae778dc156545415053f38c22af73335ee8", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3565u, 2, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:6773eb6d89bd273296e28fd1a", "82fb339debe9efd4cf091f62d8d455ccefe131a6f861caea67532bc6ec37f9eb", 2, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3575u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:6773be777ae7087edd21637ba", "c58b9abebc5ac8f98cadf57d62fb982a4984186969b09e7b7edf24d5c2b521e4", 0, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3582u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Continue, "skill:6773c7b3862066a7f1734bb1a", "2d53a7c0e952de021c3c97b141b4894589bc5ffcfe61394c147834d14598380f", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3587u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:67513ec6a7c43250608f34aaa", "a27c6463884d12ea52da03cc172033d4137aa4d1ac51475675db7984050c7161", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3599u, 3, false, ContinuationTimingBasis.NaturalWindow, ContinuationDecision.Unknown, "skill:67c001cc9755e37462d5e541a", "ebee2b6213d932515eb87f555acc2a8f42a77e364baf537ec5bc06dca1cf053f", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3600u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:67c00210f2949cf721964ad5a", "14a6b3eaee88aaa23ba0ad20f2b1a129092cea93c07b125633c62b5a4a95ed24", 2, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3611u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:67c97bf64b9247cc1280d50ca", "e8bfbec68caa5a821d8a4e4ddc1913aea07d52564e5081f2ed7e29b177c1f891", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3617u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Stop, "skill:67dbc4ba8a5c78c37f23e784a", "167e204f9cd97e0541b254940e3458fda65574ba005b550cdae999d68547df79", 0, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3621u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Stop, "skill:67c002ffb9fb2371a765951ea", "1d5395396a3e117ae71e190d0f6595cc30ba643f15905533867cc755ca4d2d67", 2, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3625u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:67dbce1521821b610dda076da", "f39c2bb9feb0b0f3b537e42ab6b2d1333a182a20229b5ec0f9c2b9795277d29c", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3633u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:67f76f5be0ec1909f75123dea", "76e94390d7eac7357f44981105260a359fa7feb9f25d78dc2b40b3bb65320bb3", 2, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3635u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Continue, "skill:67ee35ce286f7cabf0b2b98da", "97201f27ce2fcbdfc96d67c0a13b06d577fe88a009f8d048e986f1532163814b", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3641u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Stop, "skill:68008caec3b5c9352171fab0a", "64f89710778dd9a778483e52a7a8efb3c90bcdc27ab47b0d6273d965022a3546", 4, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3646u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Stop, "skill:68008ba93f1a47470ac19091a", "db31cbf3a63cd95034261c4036bd6657f8cb31999a55ae7183df71f55c4abc6a", 4, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3648u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:680a0c7e99c624aa846c9382a", "834f29ab70f122c90ec0497ff01220b0a99b1cf70b543b5879a02d0c1f4c5a05", 3, false, false, false, false, false, false, new ContinuationRefund[1]
			{
				new ContinuationRefund(ContinuationRefundScope.CurrentAction, 2)
			}),
			new ContinuationDefinition(3651u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:681c3d33f2949c1a83831147a", "7654d314c10c940151e08be78259f745d0c6669f79480bd7c4a9eb18a27d702d", 3, false, false, false, false, false, false, new ContinuationRefund[1]
			{
				new ContinuationRefund(ContinuationRefundScope.CurrentAction, 2)
			}),
			new ContinuationDefinition(3655u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Stop, "skill:682eca6e6523417562dfb26ba", "ae732ec674a3e1100e3bf725c1e3279ff02e6b888fa8b12c9d78765d2a263697", 2, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3659u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:6837f56a21821bbfdb2a9e91a", "6e0e27e8958fa5e3b2f5e212c4f744e295be38d8c1367cac918a625f507e9f9d", 2, false, false, false, false, false, false, new ContinuationRefund[1]
			{
				new ContinuationRefund(ContinuationRefundScope.Self, 2, 2)
			}),
			new ContinuationDefinition(3667u, 2, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:682ecb5809664cca98feecc9a", "efa526b2e59fb54998db324e4981886239feb2e26682b8d8cf82aa4c54efe552", 2, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3670u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:684a93243f1a470b6e8a3cdca", "53811140729f8851413fbfa89cd3100ffe8f894620691ed597e5377373f7b80c", 4, false, false, false, false, false, false, new ContinuationRefund[1]
			{
				new ContinuationRefund(ContinuationRefundScope.OtherSkill, 2)
			}),
			new ContinuationDefinition(3676u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Continue, "skill:6853aa3a213929ab1dde8ccaa", "0f65591278ea6e2422bf22c5a5de5540903d1daea6615021ef62e62ca3ae4221", 4, false, false, false, false, false, false, new ContinuationRefund[1]
			{
				new ContinuationRefund(ContinuationRefundScope.Specific, 2, 0, 3673u)
			}),
			new ContinuationDefinition(3681u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:6881b607213929ab1da0bf96a", "04484380ac144d4da37931c3e31e0f3375da290b0f70a2d46a057fbf4b5a487f", 4, false, false, false, false, false, false, new ContinuationRefund[1]
			{
				new ContinuationRefund(ContinuationRefundScope.OtherSkill, 2, 0, 0u, true)
			}),
			new ContinuationDefinition(3685u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:6841932e3d029cca224d9c82a", "ad64243dac97a471a8c7a0825b1b13ddacbddbbebbc13bb4592af050eaf14b8b", 2, true, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3688u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:6853aad4a7c43263da28cdb0a", "c794b05d9ee20e0a485550951f00c23faefa01d4877d4e41d1445111f1723cc1", 3, false, false, false, false, false, false, new ContinuationRefund[1]
			{
				new ContinuationRefund(ContinuationRefundScope.OtherSkill, 2, 0, 0u, true)
			}),
			new ContinuationDefinition(3695u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Stop, "skill:68528d67ce5ec90ca65d436aa", "c28fc038bf9a42e87d50f8b3c53f6cecd4d3504e066620f33acce7741ab9b6b7", 5, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3700u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:6853acf0862066586c5b5ea3a", "78b58a5160b897de620b84dd0358c4bb0b717789e71e6aabba0a99fde1609d56", 3, false, false, false, false, false, false, new ContinuationRefund[1]
			{
				new ContinuationRefund(ContinuationRefundScope.OtherSkill, 2)
			}),
			new ContinuationDefinition(3709u, 2, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Continue, "skill:686ddf48f2949c1a83d44cbba", "800a41e0a94384f67982a57668ee903b1b8fa34b103b8d303258b434b253e6be", 2, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3714u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:6881b75e99c624aa84af1426a", "72938d41f22d8473a4a092360d00924e0f042e84a7cf63aa14af889fc6ff9a54", 0, true, false, false, false, false, false, new ContinuationRefund[2]
			{
				new ContinuationRefund(ContinuationRefundScope.HighestPriority, 2),
				new ContinuationRefund(ContinuationRefundScope.SameBloodlineBench, 2)
			}),
			new ContinuationDefinition(3715u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:688b01fe7ae70877b52f94b6a", "000a68b98f2b18b7050c2ffb3779d85a0f7ada7398435db9627d3a82f008dc4a", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3725u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:689469f4189f86d5e1cec89ea", "20e8b8d5f9cd98255a9016f26d429fdfc92c450d9b86ca68145f23f1363101f4", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3729u, 4, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:68a68633ee97ef4a7679cf71a", "68f47364dfbb04f8b20a2f253207b036b8585375787abff6b9c414d9bddf294b", 4, true, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3732u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:68a686e9b9fb230b035d097aa", "3bdae6d91a7c0839baab16d74e53e46a54ae273cd20048d2144f5f3743bfce20", 4, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3738u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:68b01a1c9755e3437ae8532ba", "80bbcee1712a178c424c0e8aea78d23677e1f4b05b01fc92eef4b27cee55321e", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3740u, 5, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:68b01a91ee97ef4a766c6999a", "dce2a6040243ae583a7c87ed709c569a5948ae534bee08f22a00293e8cb8eca2", 5, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3741u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:68b01a73a674f439f95350a5a", "164035cd252e44d5a89fccc45111412753a025de33e58293cc72d0168ba7a711", 2, true, false, false, false, false, false, new ContinuationRefund[1]
			{
				new ContinuationRefund(ContinuationRefundScope.OtherSkill, 2)
			}),
			new ContinuationDefinition(3752u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Continue, "skill:68c27c3df08210a1fe8f7fc6a", "05eb7096c9db4e23430803399e846c41a152375cdc037ab66552817e0cd28348", 5, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3757u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:68f09421149854abcb507e6ba", "5589a2241ad263d2a9757ddba444207a192f73677ac08ae4085365cec60a9c19", 3, false, false, false, false, false, false, new ContinuationRefund[1]
			{
				new ContinuationRefund(ContinuationRefundScope.OtherSkill, 3, 3)
			}),
			new ContinuationDefinition(3768u, 5, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Continue, "skill:6903115d816a3fbc4b319c8ba", "91e93c3ed1cb47bddd6095988fc8bcc1cfcc6a92c7da69124a81128da423805f", 5, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3779u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Stop, "skill:691564f0189f8690821acbffa", "21e53f5c66fa228d86199ead3049ee9d11d6d592038d1a7b3fc3c26772dabe80", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3783u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Stop, "skill:691ec386286f7c4cbbcd37e1a", "c61245e04c3da394dc873c90b03b15c9c3c782441977da2e9fde10963c2bd49c", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3786u, 0, false, ContinuationTimingBasis.Unknown, ContinuationDecision.Unknown, "skill:6927c2a3a674f47e481fae3ea", "2e15661202acb0d53d08156728de5a820022afd78ac32458f559d7f1398f11b2", 0, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3792u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Stop, "skill:6927c19f89bd27b26777cbe3a", "401463fd63721b65be4ef90725077ee3974afc2a7a707879ee944b777bd74336", 2, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3794u, 4, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Continue, "skill:6930f323f2949c49c7bc5259a", "be5c856e892eab2ac23372825f338bdfd58983972fc8a632f670c0a71e71f686", 4, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3805u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Stop, "skill:6968666beef9cb2998072610a", "81202b7ef09f5c7b0ff51841831ee752e1f12e0dbb6e49bb99005f40ed7f7b2e", 4, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3813u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:697198ec09664c86129c128ba", "750915b37282aa4540fac617e290d38fd946a74994167d216ad798d77fe9d66d", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3816u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Stop, "skill:6971997efe975fae2561ad9ca", "1718870c9c1005fef81306747e55d339ad47ddd0d57f3bece257ef6bfc36df68", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3821u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Stop, "skill:697199e7466d4108fe65238aa", "e538c8a07b49025727efe4b2ec65218e224706e218ead918b7b37050726f84a4", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3843u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:69bb700a189f8658d989f990a", "f79527e8cefd51bbfb5bc3feac60d65d322fce5fa6f21260fcef0499be7e0a79", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3854u, 5, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:69c4ad400d2b31ab450877dea", "39d69a10ecbce223e9ceffa968de6882e620cfddefed2fdc7dfbfaa8ae8158c2", 5, false, false, false, false, false, false, new ContinuationRefund[1]
			{
				new ContinuationRefund(ContinuationRefundScope.OtherSkill, 2)
			}),
			new ContinuationDefinition(3860u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Stop, "skill:69d722944b92479797977ea7a", "ea78a72bae16cbcdb90b211adb15aae31269520b85324b12979e3674be5c00d8", 2, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3864u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:69e98cf20d2b316d5012c223a", "c063fa11eec2b39222dbe541b0857f9c3dd3cc76a106ee1e4d4226a8ae14025e", 2, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3865u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Stop, "skill:69e98d25f08210f0e34a011da", "08ea41f6dd6b675535d8ad7ec168a709e4d5e1235f85bb5feee80ae2341665ee", 2, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3871u, 4, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:6a867bb49755e3e330dca643a", "3f12f886df4d6bdeff90f62b3b3460c15fb5ee544053188c13b91cde31e82819", 4, true, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3874u, 0, false, ContinuationTimingBasis.Unknown, ContinuationDecision.Unknown, "skill:69f2ed56816a3fbd38e5223ba", "78be91df47d4046c7032e4ad18ef3cc67b0a956095fe05a91af4b105c806c2cf", 0, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3875u, 2, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:69f2ed757ae70807806dadd4a", "ee409bfeda456206b5c9e0b98846f356dff0ac6894a8b8c82936fb733073d794", 2, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3880u, 0, true, ContinuationTimingBasis.ControlPause, ContinuationDecision.Stop, "skill:6aab6109862066c39b6e5c00a", "eecdfe10e31b5f318d271029c117662541078d708f07b92bf6771d24ccb2d7bb", 2, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3883u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:6aab611ea09a9b06acd05e2ba", "407e7919a18f9075e8eaeb8662715d0814237e4a0a635426c5d2fb9a1fa305d3", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3893u, 0, false, ContinuationTimingBasis.Unknown, ContinuationDecision.Unknown, "skill:6a17b9694b9247c3a96e7d8da", "d6f234923ce7613199babcba730b12a620f4de8e1f5075cc23045555d8a2fd9d", 0, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3899u, 2, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:6aab62ce862066c39b6e8e54a", "45e374bb494dacd33eb93b807622c63d6c80691d8d808916ceb0b1e47c8f9140", 2, false, false, false, false, false, false, new ContinuationRefund[1]
			{
				new ContinuationRefund(ContinuationRefundScope.OtherSkill, 2, 2)
			}),
			new ContinuationDefinition(3905u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:6a224760f082102969327a1ea", "9ccfac3f6e7c81065dd0eaa3f8cbb06f7f3fec7bdbaa8f715ae3ec39bd2587fe", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3909u, 0, false, ContinuationTimingBasis.Unknown, ContinuationDecision.Unknown, "skill:6a224829fe975ff5a90783d8a", "a5c8e4b781dc7d2b9383166e685697511cd68b7e14591be6d51190e480b94593", 0, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3911u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:6a3c955ab9fb23b82f545dada", "f5fbf563c8cd3c5de7b9b4969b1b61b5875cd89c4f21804a59c8576fa199922c", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3913u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:6a3c95adf08210416650650da", "0cbd77cd4aea6f50a1063d504c3bc4139b819dbd66cf00f27dc5d7ecf921636f", 3, false, false, false, false, false, false, new ContinuationRefund[1]
			{
				new ContinuationRefund(ContinuationRefundScope.CurrentAction, 2)
			}),
			new ContinuationDefinition(3917u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:6a45dc08e0ec1942a98f980aa", "216d528d0edad7672740ce75583e451c6767e525f56e4b4ffda3e4d5b978f7ac", 2, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3918u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Stop, "skill:6a45dc337ae708dc69aeed57a", "9e756a27d8edd9bbe4ea0a962f058704c6ee3ffeca4c595d16a6b3da92b8c416", 4, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3919u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:6a45dc97f2949c1a3d9b309fa", "d3390047557c9408220e6f50c626d01b6c25eae3a1f0fbde58319423888917a2", 2, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3921u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:6a3c964bf2949c1a3d91f097a", "b9840a53c21fccaf15ae9a5e10a97cdd1edb96c3e9fc7c766245f3410391e654", 4, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3926u, 2, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:6a45dd66bd02209cfdf46800a", "c72db39a0dbeacee21634e3b15b2780ef2a09c04055ce1896338b950f1f19177", 2, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3927u, 2, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:6a45dd864b924722c76b6069a", "11297c7beabe8630e2b9661165dfc57c3f4919e2ebd82e95333f199e9143b899", 2, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3932u, 4, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Stop, "skill:6a617d643f1a4766d7a89743a", "40e1cb879bdb3210cfa592a21fb5ba64aca4540a077fb41499058ce7adefdcf4", 4, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3936u, 4, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Stop, "skill:6a617f912eea6570537f56b9a", "1e9a118c49310e2dbe0285b6e6f58a8ba067866f00db83bc62e4b63acb6eca00", 4, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3941u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Stop, "skill:6a73f1aeeef9cbe9e8f12a66a", "d16362e7e680db4cb0d953da56f77e6bfb00d768872561ae4b62c740a2ef1685", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3948u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:6a742ae82eea65bc452cead2a", "f89f1298ff46d6d4a2d41bb13492ec225e749f5702b6b7f97e6c243feb99bb05", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3951u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:6a7d4777fe975fa4a67e31a7a", "b15c8a12aeca42c93c7b3bed54fcdd7695f75148f7bf2ad25fee6818eea43839", 4, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3971u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:6a98e422bd0220ac410468a5a", "81d3cd5657e9d2f493756b67501a1110341c0a264e7a57f03297940fc6ce4f6a", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3973u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Stop, "skill:6aa21cc09755e389247fd074a", "e4512ab335344a147b624f34aef45eccc8e2893c197d2265e8a93b9b85672e93", 0, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3975u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:6aa21c4f1c90b60cdf75c078a", "77e25ba193fa2818c9dd70897bb84fd31d4f1180a53be749f38068116a5b7cdf", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3982u, 2, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:6ab4a5377ae7087f84536420a", "18232541ead69eabe2583de92df9963ad7650dfcc1a0bbe81a9d729157d46b7c", 2, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3987u, 3, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Unknown, "skill:6ab4a5381c90b6c3a0d9b2c5a", "2053dc7f776df3740c0c8f88eeb65f08cd73173625effee8a460bca6b0f6b9d2", 3, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(3994u, 0, false, ContinuationTimingBasis.Unknown, ContinuationDecision.Unknown, "skill:6ad99c5989bd275dd445ba56a", "17d19341f6b1b8a700ab1eb829bf8c39f8b640d2d2864af5f898bcdf77d4994c", 0, false, false, false, false, false, false, Array.Empty<ContinuationRefund>()),
			new ContinuationDefinition(10004u, 0, false, ContinuationTimingBasis.ObservedExecutions, ContinuationDecision.Continue, "skill:5d352be5558b81140fe3c0ffa", "0dcb622cd51882848e366fa91f72ddc9ca99e751e7e705c47871e1030f82f140", 5, false, false, false, false, false, false, Array.Empty<ContinuationRefund>())
		}.ToDictionary((ContinuationDefinition r) => r.ukdgmvmjcYO());
	}
}
