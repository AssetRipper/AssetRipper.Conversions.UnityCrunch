using AssetRipper.Conversions.UnityCrunch.Helpers;
using AssetRipper.Conversions.UnityCrunch.InlineArrays;
using AssetRipper.Conversions.UnityCrunch.Structures;

namespace AssetRipper.Conversions.UnityCrunch.GlobalFunctions;

[MangledName("??0crn_unpacker@crnd@@QEAA@XZ")]
[DemangledName("public: __cdecl crnd::crn_unpacker::crn_unpacker(void)")]
internal static partial class crn_unpacker_Constructor
{
	public unsafe static void* Invoke(void* @this)
	{
		unchecked
		{
			((crnd_crn_unpacker*)@this)->m_magic = 519686845;
			((crnd_crn_unpacker*)@this)->m_pData = null;
			((crnd_crn_unpacker*)@this)->m_data_size = 0;
			((crnd_crn_unpacker*)@this)->m_pHeader = null;
			symbol_codec_Constructor.Invoke(&((crnd_crn_unpacker*)@this)->m_codec);
			crnd_static_huffman_data_model* reference_encoding_dm = &((crnd_crn_unpacker*)@this)->m_reference_encoding_dm;
			static_huffman_data_model_Constructor_c98ih8.Invoke(reference_encoding_dm);
			InlineArray2_crnd_static_huffman_data_model* endpoint_delta_dm = &((crnd_crn_unpacker*)@this)->m_endpoint_delta_dm;
			crnd_static_huffman_data_model* ptr = (crnd_static_huffman_data_model*)endpoint_delta_dm;
			crnd_static_huffman_data_model* ptr2 = ptr + 2L;
			crnd_static_huffman_data_model* ptr3 = ptr;
			while (true)
			{
				void* ptr4 = ptr3;
				static_huffman_data_model_Constructor_c98ih8.Invoke(ptr4);
				if (ExceptionInfo.Current == null)
				{
					crnd_static_huffman_data_model* ptr5 = (crnd_static_huffman_data_model*)ptr4 + 1;
					if (ptr5 != ptr2)
					{
						ptr3 = ptr5;
						continue;
					}
					InlineArray2_crnd_static_huffman_data_model* selector_delta_dm = &((crnd_crn_unpacker*)@this)->m_selector_delta_dm;
					crnd_static_huffman_data_model* ptr6 = (crnd_static_huffman_data_model*)selector_delta_dm;
					crnd_static_huffman_data_model* ptr7 = ptr6 + 2L;
					crnd_static_huffman_data_model* ptr8 = ptr6;
					while (true)
					{
						void* ptr9 = ptr8;
						static_huffman_data_model_Constructor_c98ih8.Invoke(ptr9);
						if (ExceptionInfo.Current == null)
						{
							crnd_static_huffman_data_model* ptr10 = (crnd_static_huffman_data_model*)ptr9 + 1;
							if (ptr10 != ptr7)
							{
								ptr8 = ptr10;
								continue;
							}
							crnd_vector_rgfndh* color_endpoints = &((crnd_crn_unpacker*)@this)->m_color_endpoints;
							vector_unsigned_int_Constructor.Invoke(color_endpoints);
							if (ExceptionInfo.Current == null)
							{
								crnd_vector_rgfndh* color_selectors = &((crnd_crn_unpacker*)@this)->m_color_selectors;
								vector_unsigned_int_Constructor.Invoke(color_selectors);
								if (ExceptionInfo.Current == null)
								{
									crnd_vector_h6df48* alpha_endpoints = &((crnd_crn_unpacker*)@this)->m_alpha_endpoints;
									vector_unsigned_short_Constructor.Invoke(alpha_endpoints);
									if (ExceptionInfo.Current == null)
									{
										crnd_vector_h6df48* alpha_selectors = &((crnd_crn_unpacker*)@this)->m_alpha_selectors;
										vector_unsigned_short_Constructor.Invoke(alpha_selectors);
										if (ExceptionInfo.Current == null)
										{
											vector_struct_crnd_crn_unpacker_block_buffer_element_Constructor.Invoke(&((crnd_crn_unpacker*)@this)->m_block_buffer);
											if (ExceptionInfo.Current == null)
											{
												return @this;
											}
											ExceptionInfo current = ExceptionInfo.Current;
											ExceptionInfo.Current = null;
											vector_unsigned_short_Destructor.Invoke(alpha_selectors);
											if (ExceptionInfo.Current != null)
											{
												return null;
											}
											ExceptionInfo.Current = current;
										}
										ExceptionInfo current2 = ExceptionInfo.Current;
										ExceptionInfo.Current = null;
										vector_unsigned_short_Destructor.Invoke(alpha_endpoints);
										if (ExceptionInfo.Current != null)
										{
											return null;
										}
										ExceptionInfo.Current = current2;
									}
									ExceptionInfo current3 = ExceptionInfo.Current;
									ExceptionInfo.Current = null;
									vector_unsigned_int_Destructor.Invoke(color_selectors);
									if (ExceptionInfo.Current != null)
									{
										return null;
									}
									ExceptionInfo.Current = current3;
								}
								ExceptionInfo current4 = ExceptionInfo.Current;
								ExceptionInfo.Current = null;
								vector_unsigned_int_Destructor.Invoke(color_endpoints);
								if (ExceptionInfo.Current != null)
								{
									return null;
								}
								ExceptionInfo.Current = current4;
							}
							ExceptionInfo current5 = ExceptionInfo.Current;
							ExceptionInfo.Current = null;
							crnd_static_huffman_data_model* ptr11 = (crnd_static_huffman_data_model*)selector_delta_dm;
							nint num = (nint)(ptr11 + 2L);
							while (true)
							{
								crnd_static_huffman_data_model* ptr12 = (crnd_static_huffman_data_model*)(num + (nint)(-1) * sizeof(crnd_static_huffman_data_model));
								static_huffman_data_model_Destructor.Invoke(ptr12);
								if (ExceptionInfo.Current != null)
								{
									return null;
								}
								if (ptr12 == ptr11)
								{
									break;
								}
								num = (nint)ptr12;
							}
							ExceptionInfo.Current = current5;
							break;
						}
						ExceptionInfo current6 = ExceptionInfo.Current;
						ExceptionInfo.Current = null;
						if (ptr6 != ptr9)
						{
							nint num2 = (nint)ptr9;
							while (true)
							{
								crnd_static_huffman_data_model* ptr13 = (crnd_static_huffman_data_model*)(num2 + (nint)(-1) * sizeof(crnd_static_huffman_data_model));
								static_huffman_data_model_Destructor.Invoke(ptr13);
								if (ExceptionInfo.Current != null)
								{
									return null;
								}
								if (ptr13 == ptr6)
								{
									break;
								}
								num2 = (nint)ptr13;
							}
						}
						ExceptionInfo.Current = current6;
						break;
					}
					ExceptionInfo current7 = ExceptionInfo.Current;
					ExceptionInfo.Current = null;
					crnd_static_huffman_data_model* ptr14 = (crnd_static_huffman_data_model*)endpoint_delta_dm;
					nint num3 = (nint)(ptr14 + 2L);
					while (true)
					{
						crnd_static_huffman_data_model* ptr15 = (crnd_static_huffman_data_model*)(num3 + (nint)(-1) * sizeof(crnd_static_huffman_data_model));
						static_huffman_data_model_Destructor.Invoke(ptr15);
						if (ExceptionInfo.Current != null)
						{
							return null;
						}
						if (ptr15 == ptr14)
						{
							break;
						}
						num3 = (nint)ptr15;
					}
					ExceptionInfo.Current = current7;
					break;
				}
				ExceptionInfo current8 = ExceptionInfo.Current;
				ExceptionInfo.Current = null;
				if (ptr != ptr4)
				{
					nint num4 = (nint)ptr4;
					while (true)
					{
						crnd_static_huffman_data_model* ptr16 = (crnd_static_huffman_data_model*)(num4 + (nint)(-1) * sizeof(crnd_static_huffman_data_model));
						static_huffman_data_model_Destructor.Invoke(ptr16);
						if (ExceptionInfo.Current != null)
						{
							return null;
						}
						if (ptr16 == ptr)
						{
							break;
						}
						num4 = (nint)ptr16;
					}
				}
				ExceptionInfo.Current = current8;
				break;
			}
			ExceptionInfo current9 = ExceptionInfo.Current;
			ExceptionInfo.Current = null;
			static_huffman_data_model_Destructor.Invoke(reference_encoding_dm);
			if (ExceptionInfo.Current != null)
			{
				return null;
			}
			ExceptionInfo.Current = current9;
			return null;
		}
	}
}
