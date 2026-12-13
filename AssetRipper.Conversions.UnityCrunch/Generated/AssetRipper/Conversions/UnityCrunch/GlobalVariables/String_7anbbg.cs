using System.Runtime.CompilerServices;
using AssetRipper.Conversions.UnityCrunch.Helpers;
using AssetRipper.Conversions.UnityCrunch.InlineArrays;

namespace AssetRipper.Conversions.UnityCrunch.GlobalVariables;

[MangledName("??_C@_0CC@GJMHEPH@pCodesizes?$FLsym_index?$FN?5?$DN?$DN?5codesiz@")]
[DemangledName("\"pCodesizes[sym_index] == codesiz\"...")]
[CleanName("String")]
internal static partial class String_7anbbg
{
	[FixedAddressValueType]
	private static InlineArray34_SByte __value;

	public unsafe static InlineArray34_SByte* Pointer => unchecked((InlineArray34_SByte*)Unsafe.AsPointer(ref __value));

	public static InlineArray34_SByte Value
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

	unsafe static String_7anbbg()
	{
		Value = InlineArrayHelper.Create<InlineArray34_SByte, byte>("pCodesizes[sym_index] == codesize\0"u8);
		PointerIndices.Register(Pointer);
	}
}
