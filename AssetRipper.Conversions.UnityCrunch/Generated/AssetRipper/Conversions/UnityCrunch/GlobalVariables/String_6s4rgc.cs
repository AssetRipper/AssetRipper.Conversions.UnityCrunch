using System.Runtime.CompilerServices;
using AssetRipper.Conversions.UnityCrunch.Helpers;
using AssetRipper.Conversions.UnityCrunch.InlineArrays;

namespace AssetRipper.Conversions.UnityCrunch.GlobalVariables;

[MangledName("??_C@_09GBHJNKCG@index?5?$DM?52?$AA@")]
[DemangledName("\"index < 2\"")]
[CleanName("String")]
internal static partial class String_6s4rgc
{
	[FixedAddressValueType]
	private static InlineArray10_SByte __value;

	public unsafe static InlineArray10_SByte* Pointer => unchecked((InlineArray10_SByte*)Unsafe.AsPointer(ref __value));

	public static InlineArray10_SByte Value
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

	unsafe static String_6s4rgc()
	{
		Value = InlineArrayHelper.Create<InlineArray10_SByte, byte>("index < 2\0"u8);
		PointerIndices.Register(Pointer);
	}
}
