using System.Runtime.CompilerServices;
using AssetRipper.Conversions.UnityCrunch.Helpers;
using AssetRipper.Conversions.UnityCrunch.InlineArrays;

namespace AssetRipper.Conversions.UnityCrunch.GlobalVariables;

[MangledName("??_C@_0DN@BKINGKOB@crnd_validate_file?$CI?$CGnew_header?0?5@")]
[DemangledName("\"crnd_validate_file(&new_header, \"...")]
[CleanName("String")]
internal static partial class String_82dmwb
{
	[FixedAddressValueType]
	private static InlineArray61_SByte __value;

	public unsafe static InlineArray61_SByte* Pointer => unchecked((InlineArray61_SByte*)Unsafe.AsPointer(ref __value));

	public static InlineArray61_SByte Value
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

	unsafe static String_82dmwb()
	{
		Value = InlineArrayHelper.Create<InlineArray61_SByte, byte>("crnd_validate_file(&new_header, actual_base_data_size, NULL)\0"u8);
		PointerIndices.Register(Pointer);
	}
}
