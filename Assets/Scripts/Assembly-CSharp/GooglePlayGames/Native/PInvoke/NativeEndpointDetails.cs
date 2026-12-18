using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using GooglePlayGames.BasicApi.Nearby;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke
{
	internal class NativeEndpointDetails : BaseReferenceHolder
	{
		internal NativeEndpointDetails(IntPtr pointer)
			: base(pointer)
		{
		}

		internal string EndpointId()
		{
			return PInvokeUtilities.OutParamsToString((byte[] out_arg, UIntPtr out_size) => NearbyConnectionTypes.EndpointDetails_GetEndpointId(SelfPtr(), out_arg, out_size));
		}

		internal string Name()
		{
			return PInvokeUtilities.OutParamsToString((byte[] out_arg, UIntPtr out_size) => NearbyConnectionTypes.EndpointDetails_GetName(SelfPtr(), out_arg, out_size));
		}

		internal string ServiceId()
		{
			return PInvokeUtilities.OutParamsToString((byte[] out_arg, UIntPtr out_size) => NearbyConnectionTypes.EndpointDetails_GetServiceId(SelfPtr(), out_arg, out_size));
		}

		protected override void CallDispose(HandleRef selfPointer)
		{
			NearbyConnectionTypes.EndpointDetails_Dispose(selfPointer);
		}

		internal EndpointDetails ToDetails()
		{
			return new EndpointDetails(EndpointId(), Name(), ServiceId());
		}

		internal static NativeEndpointDetails FromPointer(IntPtr pointer)
		{
			if (pointer.Equals(IntPtr.Zero))
			{
				return null;
			}
			return new NativeEndpointDetails(pointer);
		}

		[CompilerGenerated]
		private UIntPtr _003CEndpointId_003Em__0(byte[] out_arg, UIntPtr out_size)
		{
			return NearbyConnectionTypes.EndpointDetails_GetEndpointId(SelfPtr(), out_arg, out_size);
		}

		[CompilerGenerated]
		private UIntPtr _003CName_003Em__1(byte[] out_arg, UIntPtr out_size)
		{
			return NearbyConnectionTypes.EndpointDetails_GetName(SelfPtr(), out_arg, out_size);
		}

		[CompilerGenerated]
		private UIntPtr _003CServiceId_003Em__2(byte[] out_arg, UIntPtr out_size)
		{
			return NearbyConnectionTypes.EndpointDetails_GetServiceId(SelfPtr(), out_arg, out_size);
		}
	}
}
