using System.Runtime.CompilerServices;
using AssetRipper.Conversions.UnityCrunch.Helpers;
using AssetRipper.Conversions.UnityCrunch.InlineArrays;

namespace AssetRipper.Conversions.UnityCrunch.GlobalVariables;

[MangledName("??_C@_0BK@JAPIONGF@crnd_malloc?3?5size?5too?5big?$AA@")]
[DemangledName("\"crnd_malloc: size too big\"")]
[CleanName("String")]
internal static partial class String_mqjrcv
{
	[FixedAddressValueType]
	private static InlineArray26_SByte __value;

	public unsafe static InlineArray26_SByte* Pointer => unchecked((InlineArray26_SByte*)Unsafe.AsPointer(ref __value));

	public static InlineArray26_SByte Value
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

	unsafe static String_mqjrcv()
	{
		Value = InlineArrayHelper.Create<InlineArray26_SByte, byte>("crnd_malloc: size too big\0"u8);
		PointerIndices.Register(Pointer);
	}
}
