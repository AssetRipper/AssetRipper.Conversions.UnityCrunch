using System.Runtime.CompilerServices;
using AssetRipper.Conversions.UnityCrunch.Helpers;
using AssetRipper.Conversions.UnityCrunch.InlineArrays;

namespace AssetRipper.Conversions.UnityCrunch.GlobalVariables;

[MangledName("??_C@_0DC@IPOLIHPJ@num?5?$CG?$CG?5?$CInum?5?$DN?$DN?5?$HOreinterpret_cast@")]
[DemangledName("\"num && (num == ~reinterpret_cast\"...")]
[CleanName("String")]
internal static partial class String_576cmw
{
	[FixedAddressValueType]
	private static InlineArray50_SByte __value;

	public unsafe static InlineArray50_SByte* Pointer => unchecked((InlineArray50_SByte*)Unsafe.AsPointer(ref __value));

	public static InlineArray50_SByte Value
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

	unsafe static String_576cmw()
	{
		Value = InlineArrayHelper.Create<InlineArray50_SByte, byte>("num && (num == ~reinterpret_cast<uint32*>(p)[-2])\0"u8);
		PointerIndices.Register(Pointer);
	}
}
