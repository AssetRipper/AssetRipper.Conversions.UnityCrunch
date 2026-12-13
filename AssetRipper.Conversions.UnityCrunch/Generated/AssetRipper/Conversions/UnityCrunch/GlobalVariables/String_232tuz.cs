using System.Runtime.CompilerServices;
using AssetRipper.Conversions.UnityCrunch.Helpers;
using AssetRipper.Conversions.UnityCrunch.InlineArrays;

namespace AssetRipper.Conversions.UnityCrunch.GlobalVariables;

[MangledName("??_C@_0CM@KMJOAIO@new_capacity?5?$CG?$CG?5?$CInew_capacity?5?$DO?5@")]
[DemangledName("\"new_capacity && (new_capacity > \"...")]
[CleanName("String")]
internal static partial class String_232tuz
{
	[FixedAddressValueType]
	private static InlineArray44_SByte __value;

	public unsafe static InlineArray44_SByte* Pointer => unchecked((InlineArray44_SByte*)Unsafe.AsPointer(ref __value));

	public static InlineArray44_SByte Value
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

	unsafe static String_232tuz()
	{
		Value = InlineArrayHelper.Create<InlineArray44_SByte, byte>("new_capacity && (new_capacity > m_capacity)\0"u8);
		PointerIndices.Register(Pointer);
	}
}
