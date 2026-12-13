using AssetRipper.Conversions.UnityCrunch.Helpers;
using AssetRipper.Conversions.UnityCrunch.Structures;

namespace AssetRipper.Conversions.UnityCrunch.GlobalFunctions;

[MangledName("?pack_color@dxt1_block@crnd@@SAGAEBV?$color_quad@EH@2@_NI@Z")]
[DemangledName("public: static unsigned short __cdecl crnd::dxt1_block::pack_color(class crnd::color_quad<unsigned char, int> const &, bool, unsigned int)")]
[CleanName("pack_color")]
internal static partial class pack_color_ej3cup
{
	[return: NativeType("unsigned short")]
	public unsafe static short Invoke([NativeType("class crnd::color_quad<unsigned char, int> const &")] void* color, [NativeType("bool")] bool scaled, [NativeType("unsigned int")] int bias)
	{
		bool b = scaled;
		unchecked
		{
			int num = (byte)((anon_m9uqrv*)(&((crnd_color_quad*)color)->field))->field_0;
			int num2 = (byte)((anon_m9uqrv*)(&((crnd_color_quad*)color)->field))->field_1;
			int num3 = (byte)((anon_m9uqrv*)(&((crnd_color_quad*)color)->field))->field_2;
			if (b)
			{
				num = (int)((uint)(num * 31 + bias) / 255u);
				num2 = (int)((uint)(num2 * 63 + bias) / 255u);
				num3 = (int)((uint)(num3 * 31 + bias) / 255u);
			}
			num = minimum.Invoke(num, 31);
			num2 = minimum.Invoke(num2, 63);
			return (short)(minimum.Invoke(num3, 31) | (num2 << 5) | (num << 11));
		}
	}
}
