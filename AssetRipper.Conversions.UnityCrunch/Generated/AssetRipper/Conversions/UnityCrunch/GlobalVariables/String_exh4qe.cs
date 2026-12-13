using System.Runtime.CompilerServices;
using AssetRipper.Conversions.UnityCrunch.Helpers;
using AssetRipper.Conversions.UnityCrunch.InlineArrays;

namespace AssetRipper.Conversions.UnityCrunch.GlobalVariables;

[MangledName("??_C@_0O@DJHKEBCN@value?5?$DM?$DN?50xFF?$AA@")]
[DemangledName("\"value <= 0xFF\"")]
[CleanName("String")]
internal static partial class String_exh4qe
{
	[FixedAddressValueType]
	private static InlineArray14_SByte __value;

	public unsafe static InlineArray14_SByte* Pointer => unchecked((InlineArray14_SByte*)Unsafe.AsPointer(ref __value));

	public static InlineArray14_SByte Value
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

	unsafe static String_exh4qe()
	{
		Value = InlineArrayHelper.Create<InlineArray14_SByte, byte>("value <= 0xFF\0"u8);
		PointerIndices.Register(Pointer);
	}
}
