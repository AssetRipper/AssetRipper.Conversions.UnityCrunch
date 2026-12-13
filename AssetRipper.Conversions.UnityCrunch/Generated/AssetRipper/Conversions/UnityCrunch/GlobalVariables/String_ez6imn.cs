using System.Runtime.CompilerServices;
using AssetRipper.Conversions.UnityCrunch.Helpers;
using AssetRipper.Conversions.UnityCrunch.InlineArrays;

namespace AssetRipper.Conversions.UnityCrunch.GlobalVariables;

[MangledName("??_C@_0N@MHDHCCDI@num_codes?$FLc?$FN?$AA@")]
[DemangledName("\"num_codes[c]\"")]
[CleanName("String")]
internal static partial class String_ez6imn
{
	[FixedAddressValueType]
	private static InlineArray13_SByte __value;

	public unsafe static InlineArray13_SByte* Pointer => unchecked((InlineArray13_SByte*)Unsafe.AsPointer(ref __value));

	public static InlineArray13_SByte Value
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

	unsafe static String_ez6imn()
	{
		Value = InlineArrayHelper.Create<InlineArray13_SByte, byte>("num_codes[c]\0"u8);
		PointerIndices.Register(Pointer);
	}
}
