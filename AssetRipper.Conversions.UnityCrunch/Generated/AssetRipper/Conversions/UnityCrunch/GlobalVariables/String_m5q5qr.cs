using System.Runtime.CompilerServices;
using AssetRipper.Conversions.UnityCrunch.Helpers;
using AssetRipper.Conversions.UnityCrunch.InlineArrays;

namespace AssetRipper.Conversions.UnityCrunch.GlobalVariables;

[MangledName("??_C@_01GBGANLPD@0?$AA@")]
[DemangledName("\"0\"")]
[CleanName("String")]
internal static partial class String_m5q5qr
{
	[FixedAddressValueType]
	private static InlineArray2_SByte __value;

	public unsafe static InlineArray2_SByte* Pointer => unchecked((InlineArray2_SByte*)Unsafe.AsPointer(ref __value));

	public static InlineArray2_SByte Value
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

	unsafe static String_m5q5qr()
	{
		Value = InlineArrayHelper.Create<InlineArray2_SByte, byte>("0\0"u8);
		PointerIndices.Register(Pointer);
	}
}
