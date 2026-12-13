using System.Runtime.CompilerServices;
using AssetRipper.Conversions.UnityCrunch.Helpers;
using AssetRipper.Conversions.UnityCrunch.InlineArrays;

namespace AssetRipper.Conversions.UnityCrunch.GlobalVariables;

[MangledName("??_C@_0BN@PCBNPNGF@sorted_pos?5?$DM?5total_used_syms?$AA@")]
[DemangledName("\"sorted_pos < total_used_syms\"")]
[CleanName("String")]
internal static partial class String_zzatd6
{
	[FixedAddressValueType]
	private static InlineArray29_SByte __value;

	public unsafe static InlineArray29_SByte* Pointer => unchecked((InlineArray29_SByte*)Unsafe.AsPointer(ref __value));

	public static InlineArray29_SByte Value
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

	unsafe static String_zzatd6()
	{
		Value = InlineArrayHelper.Create<InlineArray29_SByte, byte>("sorted_pos < total_used_syms\0"u8);
		PointerIndices.Register(Pointer);
	}
}
