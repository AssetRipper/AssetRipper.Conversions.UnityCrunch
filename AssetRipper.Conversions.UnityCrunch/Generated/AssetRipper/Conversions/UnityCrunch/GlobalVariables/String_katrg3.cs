using System.Runtime.CompilerServices;
using AssetRipper.Conversions.UnityCrunch.Helpers;
using AssetRipper.Conversions.UnityCrunch.InlineArrays;

namespace AssetRipper.Conversions.UnityCrunch.GlobalVariables;

[MangledName("??_C@_0EG@EDDPBAMB@?$CItotal_syms?5?$DO?$DN?51?$CJ?5?$CG?$CG?5?$CItotal_syms@")]
[DemangledName("\"(total_syms >= 1) && (total_syms\"...")]
[CleanName("String")]
internal static partial class String_katrg3
{
	[FixedAddressValueType]
	private static InlineArray70_SByte __value;

	public unsafe static InlineArray70_SByte* Pointer => unchecked((InlineArray70_SByte*)Unsafe.AsPointer(ref __value));

	public static InlineArray70_SByte Value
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

	unsafe static String_katrg3()
	{
		Value = InlineArrayHelper.Create<InlineArray70_SByte, byte>("(total_syms >= 1) && (total_syms <= prefix_coding::cMaxSupportedSyms)\0"u8);
		PointerIndices.Register(Pointer);
	}
}
