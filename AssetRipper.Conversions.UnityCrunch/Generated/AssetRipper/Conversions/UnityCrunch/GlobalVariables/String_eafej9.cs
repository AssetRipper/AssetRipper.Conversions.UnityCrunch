using System.Runtime.CompilerServices;
using AssetRipper.Conversions.UnityCrunch.Helpers;
using AssetRipper.Conversions.UnityCrunch.InlineArrays;

namespace AssetRipper.Conversions.UnityCrunch.GlobalVariables;

[MangledName("??_C@_0BL@IHIHLOKN@crnd_malloc?3?5out?5of?5memory?$AA@")]
[DemangledName("\"crnd_malloc: out of memory\"")]
[CleanName("String")]
internal static partial class String_eafej9
{
	[FixedAddressValueType]
	private static InlineArray27_SByte __value;

	public unsafe static InlineArray27_SByte* Pointer => unchecked((InlineArray27_SByte*)Unsafe.AsPointer(ref __value));

	public static InlineArray27_SByte Value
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

	unsafe static String_eafej9()
	{
		Value = InlineArrayHelper.Create<InlineArray27_SByte, byte>("crnd_malloc: out of memory\0"u8);
		PointerIndices.Register(Pointer);
	}
}
