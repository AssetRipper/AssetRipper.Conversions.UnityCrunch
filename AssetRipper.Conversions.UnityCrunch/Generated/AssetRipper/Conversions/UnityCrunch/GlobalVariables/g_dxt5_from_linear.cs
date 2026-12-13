using System.Runtime.CompilerServices;
using AssetRipper.Conversions.UnityCrunch.Helpers;
using AssetRipper.Conversions.UnityCrunch.InlineArrays;

namespace AssetRipper.Conversions.UnityCrunch.GlobalVariables;

[MangledName("?g_dxt5_from_linear@crnd@@3QBEB")]
[DemangledName("unsigned char const *const crnd::g_dxt5_from_linear")]
internal static partial class g_dxt5_from_linear
{
	[FixedAddressValueType]
	private static InlineArray8_SByte __value;

	public unsafe static InlineArray8_SByte* Pointer => unchecked((InlineArray8_SByte*)Unsafe.AsPointer(ref __value));

	public static InlineArray8_SByte Value
	{
		get
		{
			return __value;
		}
		set
		{
			__value = value;
		}
	}

	unsafe static g_dxt5_from_linear()
	{
		Value = InlineArrayHelper.Create<InlineArray8_SByte, byte>(new byte[8] { 0, 2, 3, 4, 5, 6, 7, 1 });
		PointerIndices.Register(Pointer);
	}
}
