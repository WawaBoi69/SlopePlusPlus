using System;
using System.Runtime.InteropServices;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke
{
	internal class GetCaptureCapabilitiesResponse : BaseReferenceHolder
	{
		internal GetCaptureCapabilitiesResponse(IntPtr selfPointer)
			: base(selfPointer)
		{
		}

		protected override void CallDispose(HandleRef selfPointer)
		{
			VideoManager.VideoManager_GetCaptureCapabilitiesResponse_Dispose(SelfPtr());
		}

		internal CommonErrorStatus.ResponseStatus GetStatus()
		{
			return VideoManager.VideoManager_GetCaptureCapabilitiesResponse_GetStatus(SelfPtr());
		}

		internal bool RequestSucceeded()
		{
			return GetStatus() > (CommonErrorStatus.ResponseStatus)0;
		}

		internal NativeVideoCapabilities GetData()
		{
			return NativeVideoCapabilities.FromPointer(VideoManager.VideoManager_GetCaptureCapabilitiesResponse_GetVideoCapabilities(SelfPtr()));
		}

		internal static GetCaptureCapabilitiesResponse FromPointer(IntPtr pointer)
		{
			if (pointer.Equals(IntPtr.Zero))
			{
				return null;
			}
			return new GetCaptureCapabilitiesResponse(pointer);
		}
	}
}
