using System.Runtime.CompilerServices;
using AssetRipper.Conversions.UnityCrunch.Helpers;
using AssetRipper.Conversions.UnityCrunch.InlineArrays;

namespace AssetRipper.Conversions.UnityCrunch.GlobalVariables;

[MangledName("??_C@_0BA@BONAGPOI@num_bits?5?$DM?$DN?532U?$AA@")]
[DemangledName("\"num_bits <= 32U\"")]
[CleanName("String")]
internal static partial class String_ya7rpa
{
	[FixedAddressValueType]
	private static InlineArray16_SByte __value;

	public unsafe static InlineArray16_SByte* Pointer => unchecked((InlineArray16_SByte*)Unsafe.AsPointer(ref __value));

	public static InlineArray16_SByte Value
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

	unsafe static String_ya7rpa()
	{
		Value = InlineArrayHelper.Create<InlineArray16_SByte, byte>("num_bits <= 32U\0"u8);
		PointerIndices.Register(Pointer);
	}
}
