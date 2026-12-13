using System.Runtime.CompilerServices;
using AssetRipper.Conversions.UnityCrunch.Helpers;
using AssetRipper.Conversions.UnityCrunch.InlineArrays;

namespace AssetRipper.Conversions.UnityCrunch.GlobalVariables;

[MangledName("??_C@_0GA@BGEENDKK@?$CItotal_syms?5?$DO?$DN?51?$CJ?5?$CG?$CG?5?$CItotal_syms@")]
[DemangledName("\"(total_syms >= 1) && (total_syms\"...")]
[CleanName("String")]
internal static partial class String_tty2pe
{
	[FixedAddressValueType]
	private static InlineArray96_SByte __value;

	public unsafe static InlineArray96_SByte* Pointer => unchecked((InlineArray96_SByte*)Unsafe.AsPointer(ref __value));

	public static InlineArray96_SByte Value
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

	unsafe static String_tty2pe()
	{
		Value = InlineArrayHelper.Create<InlineArray96_SByte, byte>("(total_syms >= 1) && (total_syms <= prefix_coding::cMaxSupportedSyms) && (code_size_limit >= 1)\0"u8);
		PointerIndices.Register(Pointer);
	}
}
