using System.Runtime.CompilerServices;
using AssetRipper.Conversions.UnityCrunch.Helpers;
using AssetRipper.Conversions.UnityCrunch.InlineArrays;

namespace AssetRipper.Conversions.UnityCrunch.GlobalVariables;

[MangledName("??_C@_0BE@LPKGDAOF@crnd_msize?3?5bad?5ptr?$AA@")]
[DemangledName("\"crnd_msize: bad ptr\"")]
[CleanName("String")]
internal static partial class String_x22k5v
{
	[FixedAddressValueType]
	private static InlineArray20_SByte __value;

	public unsafe static InlineArray20_SByte* Pointer => unchecked((InlineArray20_SByte*)Unsafe.AsPointer(ref __value));

	public static InlineArray20_SByte Value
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

	unsafe static String_x22k5v()
	{
		Value = InlineArrayHelper.Create<InlineArray20_SByte, byte>("crnd_msize: bad ptr\0"u8);
		PointerIndices.Register(Pointer);
	}
}
