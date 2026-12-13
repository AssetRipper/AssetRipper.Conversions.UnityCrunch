using System.Runtime.CompilerServices;
using AssetRipper.Conversions.UnityCrunch.Helpers;
using AssetRipper.Conversions.UnityCrunch.InlineArrays;

namespace AssetRipper.Conversions.UnityCrunch.GlobalVariables;

[MangledName("??_C@_0BP@GCONNLPO@next_level_ofs?5?$DO?5cur_level_ofs?$AA@")]
[DemangledName("\"next_level_ofs > cur_level_ofs\"")]
[CleanName("String")]
internal static partial class String_zazx7v
{
	[FixedAddressValueType]
	private static InlineArray31_SByte __value;

	public unsafe static InlineArray31_SByte* Pointer => unchecked((InlineArray31_SByte*)Unsafe.AsPointer(ref __value));

	public static InlineArray31_SByte Value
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

	unsafe static String_zazx7v()
	{
		Value = InlineArrayHelper.Create<InlineArray31_SByte, byte>("next_level_ofs > cur_level_ofs\0"u8);
		PointerIndices.Register(Pointer);
	}
}
