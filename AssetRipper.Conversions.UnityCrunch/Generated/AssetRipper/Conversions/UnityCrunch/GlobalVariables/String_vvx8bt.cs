using System.Runtime.CompilerServices;
using AssetRipper.Conversions.UnityCrunch.Helpers;
using AssetRipper.Conversions.UnityCrunch.InlineArrays;

namespace AssetRipper.Conversions.UnityCrunch.GlobalVariables;

[MangledName("??_C@_0BM@OFEGABIL@?4?2Original?1inc?1crn_decomp?4h?$AA@")]
[DemangledName("\".\\\\Original/inc/crn_decomp.h\"")]
[CleanName("String")]
internal static partial class String_vvx8bt
{
	[FixedAddressValueType]
	private static InlineArray28_SByte __value;

	public unsafe static InlineArray28_SByte* Pointer => unchecked((InlineArray28_SByte*)Unsafe.AsPointer(ref __value));

	public static InlineArray28_SByte Value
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

	unsafe static String_vvx8bt()
	{
		Value = InlineArrayHelper.Create<InlineArray28_SByte, byte>(".\\Original/inc/crn_decomp.h\0"u8);
		PointerIndices.Register(Pointer);
	}
}
