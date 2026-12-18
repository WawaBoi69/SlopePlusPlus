namespace GooglePlayGames
{
	public static class GameInfo
	{
		private const string UnescapedApplicationId = "APP_ID";

		private const string UnescapedIosClientId = "IOS_CLIENTID";

		private const string UnescapedWebClientId = "WEB_CLIENTID";

		private const string UnescapedNearbyServiceId = "NEARBY_SERVICE_ID";

		public const string ApplicationId = "753949216792";

		public const string IosClientId = "__IOS_CLIENTID__";

		public const string WebClientId = "753949216792-k5vhnavctfnuafrb7lh2n0orlffjb74t.apps.googleusercontent.com";

		public const string NearbyConnectionServiceId = "";

		public static bool ApplicationIdInitialized()
		{
			if (!string.IsNullOrEmpty("753949216792"))
			{
				return !"753949216792".Equals(ToEscapedToken("APP_ID"));
			}
			return false;
		}

		public static bool IosClientIdInitialized()
		{
			if (!string.IsNullOrEmpty("__IOS_CLIENTID__"))
			{
				return !"__IOS_CLIENTID__".Equals(ToEscapedToken("IOS_CLIENTID"));
			}
			return false;
		}

		public static bool WebClientIdInitialized()
		{
			if (!string.IsNullOrEmpty("753949216792-k5vhnavctfnuafrb7lh2n0orlffjb74t.apps.googleusercontent.com"))
			{
				return !"753949216792-k5vhnavctfnuafrb7lh2n0orlffjb74t.apps.googleusercontent.com".Equals(ToEscapedToken("WEB_CLIENTID"));
			}
			return false;
		}

		public static bool NearbyConnectionsInitialized()
		{
			if (!string.IsNullOrEmpty(string.Empty))
			{
				return !string.Empty.Equals(ToEscapedToken("NEARBY_SERVICE_ID"));
			}
			return false;
		}

		private static string ToEscapedToken(string token)
		{
			return string.Format("__{0}__", token);
		}
	}
}
