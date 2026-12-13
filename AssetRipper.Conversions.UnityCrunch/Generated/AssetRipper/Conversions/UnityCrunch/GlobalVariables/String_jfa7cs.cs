using System.Runtime.CompilerServices;
using AssetRipper.Conversions.UnityCrunch.Helpers;
using AssetRipper.Conversions.UnityCrunch.InlineArrays;

namespace AssetRipper.Conversions.UnityCrunch.GlobalVariables;

[MangledName("??_C@_0DA@IKAFKHEK@min_new_capacity?5?$DM?5?$CI0x7FFF0000U?5@")]
[DemangledName("\"min_new_capacity < (0x7FFF0000U \"...")]
[CleanName("String")]
internal static partial class String_jfa7cs
{
	[FixedAddressValueType]
	private static InlineArray48_SByte __value;

	public unsafe static InlineArray48_SByte* Pointer => unchecked((InlineArray48_SByte*)Unsafe.AsPointer(ref __value));

	public static InlineArray48_SByte Value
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

	unsafe static String_jfa7cs()
	{
		Value = InlineArrayHelper.Create<InlineArray48_SByte, byte>("min_new_capacity < (0x7FFF0000U / element_size)\0"u8);
		PointerIndices.Register(Pointer);
	}
}
