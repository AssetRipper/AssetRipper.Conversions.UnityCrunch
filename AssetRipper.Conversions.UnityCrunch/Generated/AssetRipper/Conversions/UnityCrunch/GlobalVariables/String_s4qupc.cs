using System.Runtime.CompilerServices;
using AssetRipper.Conversions.UnityCrunch.Helpers;
using AssetRipper.Conversions.UnityCrunch.InlineArrays;

namespace AssetRipper.Conversions.UnityCrunch.GlobalVariables;

[MangledName("??_C@_0CM@KDBBDIAC@?$CIlen?5?$DO?$DN?51?$CJ?5?$CG?$CG?5?$CIlen?5?$DM?$DN?5cMaxExpect@")]
[DemangledName("\"(len >= 1) && (len <= cMaxExpect\"...")]
[CleanName("String")]
internal static partial class String_s4qupc
{
	[FixedAddressValueType]
	private static InlineArray44_SByte __value;

	public unsafe static InlineArray44_SByte* Pointer => unchecked((InlineArray44_SByte*)Unsafe.AsPointer(ref __value));

	public static InlineArray44_SByte Value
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

	unsafe static String_s4qupc()
	{
		Value = InlineArrayHelper.Create<InlineArray44_SByte, byte>("(len >= 1) && (len <= cMaxExpectedCodeSize)\0"u8);
		PointerIndices.Register(Pointer);
	}
}
