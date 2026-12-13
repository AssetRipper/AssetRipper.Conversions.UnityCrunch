using System.Runtime.CompilerServices;
using AssetRipper.Conversions.UnityCrunch.Helpers;
using AssetRipper.Conversions.UnityCrunch.InlineArrays;

namespace AssetRipper.Conversions.UnityCrunch.GlobalVariables;

[MangledName("??_C@_0BP@PAJOIOJH@model?4m_code_sizes?$FLsym?$FN?5?$DN?$DN?5len?$AA@")]
[DemangledName("\"model.m_code_sizes[sym] == len\"")]
[CleanName("String")]
internal static partial class String_8pbqr2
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

	unsafe static String_8pbqr2()
	{
		Value = InlineArrayHelper.Create<InlineArray31_SByte, byte>("model.m_code_sizes[sym] == len\0"u8);
		PointerIndices.Register(Pointer);
	}
}
