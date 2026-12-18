using SFB;

public static class directorySelector
{
	public static string get_export_path(string def_name)
	{
		ExtensionFilter[] extensions = new ExtensionFilter[1]
		{
			new ExtensionFilter("replay file", "rply")
		};
		return StandaloneFileBrowser.SaveFilePanel("Save File", "c://", def_name, extensions);
	}

	public static string get_import_file()
	{
		ExtensionFilter[] extensions = new ExtensionFilter[1]
		{
			new ExtensionFilter("replay file", "rply")
		};
		string[] array = StandaloneFileBrowser.OpenFilePanel("Open File", "c://", extensions, false);
		if (array.Length >= 1)
		{
			return array[0];
		}
		return null;
	}
	public static string get_image_file()
	{
		ExtensionFilter[] extensions = new ExtensionFilter[1]
		{
			new ExtensionFilter("Image files", "png", "jpg", "jpeg")
		};
		string[] array = StandaloneFileBrowser.OpenFilePanel("Choose Image", "", extensions, false);
		if (array.Length >= 1 && !string.IsNullOrEmpty(array[0]))
		{
			return array[0];
		}
		return null;
	}
		public static string get_audio_file()
	{
		ExtensionFilter[] extensions = new ExtensionFilter[1]
		{
			new ExtensionFilter("Audio files", "mp3", "ogg", "wav")
		};
		string[] array = StandaloneFileBrowser.OpenFilePanel("Choose Song", "", extensions, false);
		if (array.Length >= 1 && !string.IsNullOrEmpty(array[0]))
		{
			return array[0];
		}
		return null;
	}
}
