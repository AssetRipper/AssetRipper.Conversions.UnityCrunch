using System.Runtime.CompilerServices;
using AssetRipper.Conversions.UnityCrunch.Helpers;
using AssetRipper.Conversions.UnityCrunch.InlineArrays;

namespace AssetRipper.Conversions.UnityCrunch.GlobalVariables;

[MangledName("??_C@_0BH@OAHGHCMP@t?5?$DM?5?$CI1U?5?$DM?$DM?5table_bits?$CJ?$AA@")]
[DemangledName("\"t < (1U << table_bits)\"")]
[CleanName("String")]
internal static partial class String_g3mv3q
{
	[FixedAddressValueType]
	private static InlineArray23_SByte __value;

	public unsafe static InlineArray23_SByte* Pointer => unchecked((InlineArray23_SByte*)Unsafe.AsPointer(ref __value));

	public static InlineArray23_SByte Value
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

	unsafe static String_g3mv3q()
	{
		Value = InlineArrayHelper.Create<InlineArray23_SByte, byte>("t < (1U << table_bits)\0"u8);
		PointerIndices.Register(Pointer);
	}
}
