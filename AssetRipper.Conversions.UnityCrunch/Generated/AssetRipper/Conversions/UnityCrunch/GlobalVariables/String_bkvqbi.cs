using System.Runtime.CompilerServices;
using AssetRipper.Conversions.UnityCrunch.Helpers;
using AssetRipper.Conversions.UnityCrunch.InlineArrays;

namespace AssetRipper.Conversions.UnityCrunch.GlobalVariables;

[MangledName("??_C@_0CB@FHBEHCLP@?$CFs?$CI?$CFu?$CJ?3?5Assertion?5failure?3?5?$CC?$CFs?$CC?6@")]
[DemangledName("\"%s(%u): Assertion failure: \\\"%s\\\"\\n\"...")]
[CleanName("String")]
internal static partial class String_bkvqbi
{
	[FixedAddressValueType]
	private static InlineArray33_SByte __value;

	public unsafe static InlineArray33_SByte* Pointer => unchecked((InlineArray33_SByte*)Unsafe.AsPointer(ref __value));

	public static InlineArray33_SByte Value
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

	unsafe static String_bkvqbi()
	{
		Value = InlineArrayHelper.Create<InlineArray33_SByte, byte>("%s(%u): Assertion failure: \"%s\"\n\0"u8);
		PointerIndices.Register(Pointer);
	}
}
