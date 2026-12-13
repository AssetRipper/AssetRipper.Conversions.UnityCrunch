using AssetRipper.Conversions.UnityCrunch.Helpers;
using AssetRipper.Conversions.UnityCrunch.Structures;

namespace AssetRipper.Conversions.UnityCrunch.GlobalFunctions;

[MangledName("?unpack_color@dxt1_block@crnd@@SA?AV?$color_quad@EH@2@G_NI@Z")]
[DemangledName("public: static class crnd::color_quad<unsigned char, int> __cdecl crnd::dxt1_block::unpack_color(unsigned short, bool, unsigned int)")]
[CleanName("unpack_color")]
internal static partial class unpack_color_gac4s5
{
	[return: NativeType("class crnd::color_quad<unsigned char, int>")]
	public unsafe static void Invoke([MangledName("agg.result")] crnd_color_quad* agg_result, [NativeType("unsigned short")] short packed_color, [NativeType("bool")] bool scaled, [NativeType("unsigned int")] int alpha)
	{
		bool b = scaled;
		short num = packed_color;
		unchecked
		{
			int num2 = (ushort)num & 0x1F;
			int num3 = ((ushort)num >> 5) & 0x3F;
			int num4 = ((ushort)num >> 11) & 0x1F;
			if (b)
			{
				num2 = (num2 << 3) | (num2 >>> 2);
				num3 = (num3 << 2) | (num3 >>> 4);
				num4 = (num4 << 3) | (num4 >>> 2);
			}
			color_quad_unsigned_char_int_Constructor.Invoke(agg_result, num4, num3, num2, alpha);
		}
	}
}
