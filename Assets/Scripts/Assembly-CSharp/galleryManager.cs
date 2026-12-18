using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;
using HutongGames.PlayMaker;
using UnityEngine;
using UnityEngine.UI;

public class galleryManager : MonoBehaviour
{
	private string PERSISTANT_DATA_PATH;

	private string DEVICEID;

	public reader read;

	public converter con;

	public asyncNotification notification;

	public string location_extionsion;

	public List<Gallery_Slot> slots;

	public Gallery_Slot pbSlot;

	public Gallery_Slot lastSlot;

	public GuiController controller;

	public recorder rec;

	public playback player;

	public GameObject main_menu_button;

	public GameObject cancel_button;

	public GameObject gallery_window;

	public GameObject main_window;

	public GameObject practice_mode;

	public Color set_seed_color;

	public Sprite set_seed_sprite;

	public Color normal_color;

	public Sprite normal_sprite;

	public Sprite empty_sprite;

	public GameObject saving_instructions;

	public GameObject import_overwrite_confirmation;

	public GameObject overwrite_confirmation;

	public GameObject load_tooltip;

	public GameObject exporting;

	public GameObject loading;

	public GameObject additionalInformationPannel;

	public GameObject informationPannel;

	public GameObject actions_container;

	public GameObject no_empty_slots_notification;

	public GameObject name_change_prompt;

	public GameObject replay_content_window;

	public GameObject webglLoading;

	public GameObject VersionError;

	public InputField nameField;

	public GameObject[] disableOnSaving;

	public GameObject exit_button;

	[SerializeField]
	private bool saving;

	[SerializeField]
	private bool saving_auto;

	private string pending_autorun_path;

	private string pending_autorun_name;

	private string pending_autorun_oldname;

	public bool buttonsDisabled;

	private ColorBlock activeColorBlock;

	private ColorBlock inactiveColorBlock;

	[SerializeField]
	private int pending_file_loc = -3;

	public headerStruct pendingHC;

	public AudioSource gameMusic;

	public MeshRenderer playerMesh;

	private string DEBUGSTRING;

	public recording_class pending_rc;

	public GameObject badWordObj;

	private void Start()
	{
		PERSISTANT_DATA_PATH = Application.persistentDataPath;
		DEVICEID = SystemInfo.deviceUniqueIdentifier;
		ColorBlock colors = slots[0].interactive.colors;
		activeColorBlock.normalColor = colors.highlightedColor;
		activeColorBlock.highlightedColor = colors.highlightedColor;
		activeColorBlock.pressedColor = colors.highlightedColor;
		activeColorBlock.disabledColor = colors.highlightedColor;
		activeColorBlock.colorMultiplier = colors.colorMultiplier;
		inactiveColorBlock.normalColor = colors.normalColor;
		inactiveColorBlock.highlightedColor = colors.highlightedColor;
		inactiveColorBlock.pressedColor = colors.pressedColor;
		inactiveColorBlock.disabledColor = colors.disabledColor;
		inactiveColorBlock.colorMultiplier = colors.colorMultiplier;
		setupButtonsAsync();
	}

	private void Update()
	{
		bool flag = DEBUGSTRING != string.Empty;
		if (saving && !replay_content_window.activeInHierarchy)
		{
			saving = false;
			saving_auto = false;
			pending_autorun_path = "";
			pending_autorun_name = "";
			pending_autorun_oldname = "";
			saving_instructions.SetActive(false);
		}
		if (saving)
		{
			for (int i = 0; i < disableOnSaving.Length; i++)
			{
				disableOnSaving[i].SetActive(false);
			}
		}
		if (pending_file_loc == -1)
		{
			lastSlot.interactive.colors = activeColorBlock;
		}
		else
		{
			lastSlot.interactive.colors = inactiveColorBlock;
		}
		if (pending_file_loc == -2)
		{
			pbSlot.interactive.colors = activeColorBlock;
		}
		else
		{
			pbSlot.interactive.colors = inactiveColorBlock;
		}
		for (int j = 0; j < slots.Count; j++)
		{
			if (j == pending_file_loc)
			{
				slots[j].interactive.colors = activeColorBlock;
			}
			else
			{
				slots[j].interactive.colors = inactiveColorBlock;
			}
		}
	}

	private void hide_all_actions()
	{
		actions_container.transform.Find("NoActionsAvailable").gameObject.SetActive(false);
		actions_container.transform.Find("Play").gameObject.SetActive(false);
		actions_container.transform.Find("Info").gameObject.SetActive(false);
		actions_container.transform.Find("Save").gameObject.SetActive(false);
		actions_container.transform.Find("Import").gameObject.SetActive(false);
		actions_container.transform.Find("Export").gameObject.SetActive(false);
		actions_container.transform.Find("Clear").gameObject.SetActive(false);
		actions_container.transform.Find("CancelSaving").gameObject.SetActive(false);
	}

	private void show_saving_actions()
	{
		hide_all_actions();
		actions_container.transform.Find("Export").gameObject.SetActive(true);
		actions_container.transform.Find("CancelSaving").gameObject.SetActive(true);
	}

	private void unselect_all_slots()
	{
		pending_file_loc = -3;
		hide_all_actions();
		actions_container.transform.Find("NoActionsAvailable").gameObject.SetActive(true);
	}

	public void set_pending_file(int slot)
	{
		hide_all_actions();
		pending_file_loc = slot;
		if (slot < -2)
		{
			actions_container.transform.Find("NoActionsAvailable").gameObject.SetActive(true);
		}
		else if (slot < 0)
		{
			bool flag = ((slot == -1) ? lastSlot.used : pbSlot.used);
			actions_container.transform.Find("NoActionsAvailable").gameObject.SetActive(!flag);
			actions_container.transform.Find("Play").gameObject.SetActive(flag);
			actions_container.transform.Find("Info").gameObject.SetActive(flag);
			actions_container.transform.Find("Save").gameObject.SetActive(flag);
			actions_container.transform.Find("Export").gameObject.SetActive(flag);
		}
		else if (slots[slot].used)
		{
			actions_container.transform.Find("Play").gameObject.SetActive(true);
			actions_container.transform.Find("Info").gameObject.SetActive(true);
			actions_container.transform.Find("Import").gameObject.SetActive(true);
			actions_container.transform.Find("Export").gameObject.SetActive(true);
			actions_container.transform.Find("Clear").gameObject.SetActive(true);
		}
		else
		{
			actions_container.transform.Find("Import").gameObject.SetActive(true);
		}
	}

	public void set_run_information()
	{
		int num = pending_file_loc;
		Text component = informationPannel.transform.Find("Name").GetChild(0).GetComponent<Text>();
		Text component2 = informationPannel.transform.Find("Date").GetChild(0).GetComponent<Text>();
		Text component3 = informationPannel.transform.Find("RunLengthTitle").GetChild(0).GetComponent<Text>();
		Text component4 = informationPannel.transform.Find("50Split").GetChild(0).GetComponent<Text>();
		Text component5 = informationPannel.transform.Find("100Split").GetChild(0).GetComponent<Text>();
		Text component6 = informationPannel.transform.Find("MaxVelocity").GetChild(0).GetComponent<Text>();
		Text component7 = informationPannel.transform.Find("AvgVelocity").GetChild(0).GetComponent<Text>();
		Text component8 = informationPannel.transform.Find("MissedPoints").GetChild(0).GetComponent<Text>();
		Text component9 = informationPannel.transform.Find("Pfps").GetChild(0).GetComponent<Text>();
		Text component10 = informationPannel.transform.Find("Sens").GetChild(0).GetComponent<Text>();
		Text component11 = informationPannel.transform.Find("VersionNo").GetChild(0).GetComponent<Text>();
		component.gameObject.GetComponent<loadingTextScript>().enabled = true;
		component2.gameObject.GetComponent<loadingTextScript>().enabled = true;
		component3.gameObject.GetComponent<loadingTextScript>().enabled = true;
		component4.gameObject.GetComponent<loadingTextScript>().enabled = true;
		component5.gameObject.GetComponent<loadingTextScript>().enabled = true;
		component6.gameObject.GetComponent<loadingTextScript>().enabled = true;
		component7.gameObject.GetComponent<loadingTextScript>().enabled = true;
		component8.gameObject.GetComponent<loadingTextScript>().enabled = true;
		component9.gameObject.GetComponent<loadingTextScript>().enabled = true;
		component10.gameObject.GetComponent<loadingTextScript>().enabled = true;
		component11.gameObject.GetComponent<loadingTextScript>().enabled = true;
		headerStruct headerStruct2 = (pendingHC = read.getRunInfo(PERSISTANT_DATA_PATH + "/save" + pending_file_loc + ".rply"));
		component.gameObject.GetComponent<loadingTextScript>().enabled = false;
		component2.gameObject.GetComponent<loadingTextScript>().enabled = false;
		component3.gameObject.GetComponent<loadingTextScript>().enabled = false;
		component4.gameObject.GetComponent<loadingTextScript>().enabled = false;
		component5.gameObject.GetComponent<loadingTextScript>().enabled = false;
		component6.gameObject.GetComponent<loadingTextScript>().enabled = false;
		component7.gameObject.GetComponent<loadingTextScript>().enabled = false;
		component8.gameObject.GetComponent<loadingTextScript>().enabled = false;
		component9.gameObject.GetComponent<loadingTextScript>().enabled = false;
		component10.gameObject.GetComponent<loadingTextScript>().enabled = false;
		component11.gameObject.GetComponent<loadingTextScript>().enabled = false;
		if (pending_file_loc != num)
		{
			informationPannel.transform.parent.gameObject.SetActive(false);
			return;
		}
		component.transform.parent.Find("Rename").gameObject.SetActive(!headerStruct2.imported && pending_file_loc >= 0);
		component.text = headerStruct2.run_name;
		component2.text = DateTimeOffset.FromUnixTimeMilliseconds(headerStruct2.startTime).LocalDateTime.ToString();
		TimeSpan timeSpan = TimeSpan.FromMilliseconds(headerStruct2.deathTimestamp);
		component3.text = string.Format("{0:D2}:{1:D2}.{2:D3}", timeSpan.Minutes, timeSpan.Seconds, timeSpan.Milliseconds);
		TimeSpan timeSpan2 = TimeSpan.FromSeconds(headerStruct2.fiftySplit);
		component4.text = string.Format("{0:D2}:{1:D2}.{2:D3}", timeSpan2.Minutes, timeSpan2.Seconds, timeSpan2.Milliseconds);
		if (headerStruct2.fiftySplit <= 0f)
		{
			component4.text = "None";
		}
TimeSpan timeSpan3 = TimeSpan.FromSeconds(headerStruct2.hundredSplit);
component5.text = string.Format("{0:D2}:{1:D2}.{2:D3}", timeSpan3.Minutes, timeSpan3.Seconds, timeSpan3.Milliseconds);
if (headerStruct2.hundredSplit <= 0f)
{
component5.text = "None";
}
component6.text = headerStruct2.maxVelocity.ToString("F3");
component7.text = headerStruct2.avgVelocity.ToString("F3");
component8.text = headerStruct2.missedPoints.ToString();
component9.text = headerStruct2.pfps.ToString("F3");
component10.text = headerStruct2.sens.ToString("F3");
component11.text = headerStruct2.versionNo;
}
public void on_interact(int slot_num)
{
if (buttonsDisabled)
{
return;
}
if (slot_num < 0)
{
if (slot_num == -1 && lastSlot.loadingText.gameObject.activeInHierarchy)
{
pending_file_loc = -3;
hide_all_actions();
return;
}
if (slot_num == -2 && pbSlot.loadingText.gameObject.activeInHierarchy)
{
pending_file_loc = -3;
hide_all_actions();
return;
}
}
else if (slots[slot_num].loadingText.gameObject.activeInHierarchy)
{
pending_file_loc = -3;
hide_all_actions();
return;
}
if (saving)
{
if (slot_num >= 0)
{
on_save_callback(slot_num);
}
}
else
{
on_view_callback(slot_num);
}
}
private void on_save_callback(int slot_num)
{
recorder.singleton.gatherRCGLobals();
if (slots[slot_num].used)
{
pending_file_loc = slot_num;
overwrite_confirmation.SetActive(true);
buttonsDisabled = true;
}
else if (saving_auto)
{
save_file(slot_num, null);
}
else
{
save_file(slot_num, generate_rc(slot_num));
}
}
private void on_view_callback(int slot_num)
{
main_menu_button.SetActive(false);
pending_file_loc = slot_num;
set_pending_file(slot_num);
}
public void import_to_selected()
{
if (pending_file_loc >= 0)
{
if (slots[pending_file_loc].used)
{
import_overwrite_confirmation.SetActive(true);
}
else
{
import(pending_file_loc);
}
}
}
private void import(int location)
{
string import_file = directorySelector.get_import_file();
if (import_file != null)
{
notification.debugAddTask(import_from_path_async(import_file));
}
}
public void webglUploadCallback(string url)
{
webglLoading.SetActive(false);
if (url != null)
{
StartCoroutine(import_from_url(url));
}
}
private IEnumerator import_from_url(string url)
{
WWW url_loader = new WWW(url);
yield return url_loader;
int num = pending_file_loc;
hide_all_actions();
headerStruct rc = null;
setup_button_slot(num, rc);
slots[num].loadingText.gameObject.SetActive(true);
string text = PERSISTANT_DATA_PATH + "/save" + num + ".rply";
int num2 = read.isCurrentVersion(url_loader.bytes);
if (num2 == -1 || num2 > 1)
{
displayVersionError();
headerStruct runInfo = read.getRunInfo(text);
setup_button_slot(num, runInfo);
yield break;
}
if (num2 == 0)
{
MonoBehaviour.print("this is version zero my dude!");
recording_class rcFromURL = getRcFromURL(url_loader.bytes);
MonoBehaviour.print("I have made the rc");
con.CreateVersion1FileFromRC(rcFromURL, text);
MonoBehaviour.print("I have made version 1 from rc");
}
else
{
FileStream fileStream = File.Open(text, FileMode.Create);
fileStream.Write(url_loader.bytes, 0, url_loader.bytes.Length);
fileStream.Close();
}
read.importFile(text, text, "n/a");
setup_button_slot(num, read.getRunInfo(text));
if (num == pending_file_loc)
{
set_pending_file(num);
}
slots[num].loadingText.gameObject.SetActive(false);
}
private recording_class getRcFromURL(byte[] data)
{
MonoBehaviour.print("RC FROM URL: " + data.Length);
BinaryFormatter binaryFormatter = new BinaryFormatter();
MemoryStream memoryStream = new MemoryStream(data);
recording_class result = binaryFormatter.Deserialize(memoryStream) as recording_class;
memoryStream.Dispose();
return result;
}
private void displayVersionError()
{
VersionError.SetActive(true);
}
private async Task import_from_path_async(string path)
{
if (!File.Exists(path))
{
return;
}
int myPendingFileLoc = pending_file_loc;
notification.registerSaveAction();
hide_all_actions();
setup_button_slot(myPendingFileLoc, (headerStruct)null);
slots[myPendingFileLoc].loadingText.gameObject.SetActive(true);
loading.SetActive(false);
string newPath = PERSISTANT_DATA_PATH + "/save" + myPendingFileLoc + ".rply";
int result = await read.isCurrentVersionAsync(path);
if (result > 1)
{
displayVersionError();
headerStruct runInfo = read.getRunInfo(newPath);
setup_button_slot(myPendingFileLoc, runInfo);
notification.unregisterSaveAction();
return;
}
if (result == 0)
{
await Task.Run(() => con.convertVersion0ToVersion1(path));
}
await Task.Run(() => read.importFile(path, newPath, DEVICEID));
headerStruct result2 = await Task.Run(() => read.getRunInfo(newPath));
setup_button_slot(myPendingFileLoc, result2);
if (myPendingFileLoc == pending_file_loc)
{
set_pending_file(myPendingFileLoc);
}
slots[myPendingFileLoc].loadingText.gameObject.SetActive(false);
notification.unregisterSaveAction();
}
public void import_yes_clicked()
{
import_overwrite_confirmation.SetActive(false);
import(pending_file_loc);
}
public void yes_clicked()
{
overwrite_confirmation.SetActive(false);
if (saving_auto)
{
save_file(pending_file_loc, null);
}
else
{
save_file(pending_file_loc, generate_rc(pending_file_loc));
}
}
public void no_clicked()
{
if (saving_auto)
{
pending_file_loc = (pending_autorun_oldname.Equals("(Auto) Last Run") ? (-1) : (-2));
}
else
{
pending_file_loc = -3;
}
import_overwrite_confirmation.SetActive(false);
overwrite_confirmation.SetActive(false);
enable_buttons();
}
public void close_clicked()
{
main_menu_button.SetActive(true);
load_tooltip.SetActive(false);
pending_file_loc = -3;
informationPannel.SetActive(false);
additionalInformationPannel.SetActive(false);
enable_buttons();
}
public void play_clicked()
{
if (pending_file_loc < 0 || slots[pending_file_loc].used)
{
load_tooltip.SetActive(false);
gallery_window.SetActive(false);
exit_button.SetActive(true);
practice_mode.SetActive(false);
string path = PERSISTANT_DATA_PATH + "/save" + pending_file_loc + ".rply";
player.onRunStart(path);
}
}
public void delete_clicked()
{
string path = Application.persistentDataPath + location_extionsion + pending_file_loc + ".rply";
if (File.Exists(path))
{
File.Delete(path);
}
recording_class rc = null;
setup_button_slot(pending_file_loc, rc);
unselect_all_slots();
}
public void export_clicked()
{
recorder.singleton.gatherRCGLobals();
exportExeAsync();
}
private async Task exportExeAsync()
{
int myPendingFileLoc = pending_file_loc;
notification.registerSaveAction();
string text = "";
if (myPendingFileLoc >= 0)
{
text = slots[myPendingFileLoc].filename.text;
}
else if (myPendingFileLoc == -1 || myPendingFileLoc == -3)
{
if (PlayerPrefs.GetInt("SaveAuto", 1) == -1 && myPendingFileLoc == -3)
{
recording_class rc = generate_rc(-1);
await Task.Run(() => con.CreateVersion1FileFromRC(rc, PERSISTANT_DATA_PATH + location_extionsion + "-3.rply"));
myPendingFileLoc = -3;
text = "(Auto) Last Run";
}
else
{
text = lastSlot.filename.text;
pending_file_loc = -1;
myPendingFileLoc = -1;
}
}
else
{
text = pbSlot.filename.text;
}
string path = directorySelector.get_export_path(text);
if (!string.IsNullOrEmpty(path))
{
await Task.Run(() => File.Copy(PERSISTANT_DATA_PATH + location_extionsion + myPendingFileLoc + ".rply", path, true));
if (myPendingFileLoc < 0)
{
int a = path.LastIndexOf('/');
int b = path.LastIndexOf('\\');
a = Mathf.Max(a, b);
if (a + 1 < path.Length && path.Length - a - 1 >= 5)
{
string newName = path.Substring(a + 1, path.Length - a - 1 - 5);
if (!wordFilter.isWordSafe(newName))
{
newName = ((myPendingFileLoc < 0) ? ((myPendingFileLoc != -2) ? "(Auto) Last Run" : "(Auto) Personal Best") : ("Replay " + myPendingFileLoc));
}
await Task.Run(() => read.changeRunName(path, newName));
}
}
}
if (myPendingFileLoc == pending_file_loc)
{
load_tooltip.SetActive(false);
enable_buttons();
main_menu_button.SetActive(true);
MonoBehaviour.print(saving + " " + saving_auto);
if (saving && !saving_auto && !string.IsNullOrEmpty(path))
{
hide_all_actions();
pending_file_loc = -3;
controller.Invoke("ShowGameOverScreen", 0.1f);
}
if (!string.IsNullOrEmpty(path))
{
if (saving_auto)
{
set_pending_file(myPendingFileLoc);
}
saving = false;
saving_auto = false;
saving_instructions.SetActive(false);
buttonsDisabled = false;
}
}
notification.unregisterSaveAction();
}
private void exportWebgl()
{
webglLoading.SetActive(true);
int num = pending_file_loc;
string text = PERSISTANT_DATA_PATH + "/save" + num + ".rply";
if (num == -3)
{
if (PlayerPrefs.GetInt("SaveAuto", 1) == 1)
{
num = -1;
text = PERSISTANT_DATA_PATH + "/save-1.rply";
}
else
{
recording_class rc = generate_rc(-1);
con.CreateVersion1FileFromRC(rc, text);
}
}
if (!File.Exists(text))
{
UnityEngine.Debug.LogError("Can't export a file that doesn't exist: " + text);
webglLoading.SetActive(false);
return;
}
FileStream fileStream = File.Open(text, FileMode.Open);
byte[] array = new byte[fileStream.Length];
fileStream.Read(array, 0, array.Length);
fileStream.Close();
int count = BitConverter.ToInt32(array, 10);
string text2 = Encoding.UTF8.GetString(array, 85, count).Split(default(char))[0] + ".rply";
}
private void export_succ()
{
webglLoading.SetActive(false);
if (saving && !saving_auto)
{
controller.Invoke("ShowGameOverScreen", 0.1f);
}
set_pending_file(pending_file_loc);
saving = false;
saving_auto = false;
saving_instructions.SetActive(false);
buttonsDisabled = false;
}
public void exit_clicked()
{
galleryRunEnd();
}
private void reload_slot_ui(int position, recording_class rc)
{
saving = false;
saving_auto = false;
saving_instructions.SetActive(false);
buttonsDisabled = false;
loading.SetActive(false);
load_tooltip.SetActive(false);
main_menu_button.SetActive(true);
}
private void Leave()
{
buttonsDisabled = false;
saving = false;
saving_auto = false;
saving_instructions.SetActive(false);
gallery_window.SetActive(false);
main_window.SetActive(true);
cancel_button.SetActive(false);
unselect_all_slots();
}
public void initialize_saving_procedure()
{
buttonsDisabled = false;
saving = true;
main_menu_button.SetActive(false);
cancel_button.SetActive(true);
saving_instructions.SetActive(true);
show_saving_actions();
}
public void initialize_viewing_procedure(bool setupButtons = true)
{
buttonsDisabled = false;
cancel_button.SetActive(false);
main_menu_button.SetActive(true);
}
private void setup_button_slot(int i, headerStruct rc)
{
MonoBehaviour.print("setting up " + i);
if (rc != null)
{
slots[i].background.sprite = normal_sprite;
slots[i].filename.text = rc.run_name;
slots[i].seed.text = "Seed: " + rc.seed;
slots[i].seed_value = rc.seed;
slots[i].score.text = rc.score.ToString();
slots[i].is_set_seed = rc.runType > 0;
string text = "";
switch (rc.runType)
{
case 0:
text = ((!rc.extraText.Equals(string.Empty)) ? "Special Seed" : "Normal");
break;
case 1:
text = "Seeded";
break;
case 2:
text = "Custom";
break;
case 3:
text = "Custom (Seeded)";
break;
}
if (rc.imported)
{
text += " (Import)";
}
slots[i].mode.text = text;
slots[i].filename.gameObject.SetActive(true);
slots[i].seed.gameObject.SetActive(true);
slots[i].score.gameObject.SetActive(true);
slots[i].mode.gameObject.SetActive(true);
slots[i].background.gameObject.SetActive(true);
slots[i].interactive.gameObject.SetActive(true);
slots[i].used = true;
}
else
{
slots[i].filename.gameObject.SetActive(false);
slots[i].seed.gameObject.SetActive(false);
slots[i].score.gameObject.SetActive(false);
slots[i].background.gameObject.SetActive(true);
slots[i].interactive.gameObject.SetActive(true);
slots[i].background.sprite = empty_sprite;
slots[i].mode.gameObject.SetActive(false);
slots[i].used = false;
}
slots[i].loadingText.gameObject.SetActive(false);
}
private void setup_button_slot(int i, recording_class rc)
{
MonoBehaviour.print("setting up " + i);
if (rc != null)
{
slots[i].background.sprite = normal_sprite;
slots[i].filename.text = rc.run_name;
slots[i].seed.text = "Seed: " + rc.seed;
slots[i].seed_value = rc.seed;
slots[i].score.text = rc.score.ToString();
slots[i].is_set_seed = rc.runType > 0;
string text = "";
switch (rc.runType)
{
case 0:
text = ((!rc.extraText.Equals(string.Empty)) ? "Special Seed" : "Normal");
break;
case 1:
text = "Seeded";
break;
case 2:
text = "Custom";
break;
case 3:
text = "Custom (Seeded)";
break;
}
if (rc.imported)
{
text += " (Import)";
}
slots[i].mode.text = text;
slots[i].filename.gameObject.SetActive(true);
slots[i].seed.gameObject.SetActive(true);
slots[i].score.gameObject.SetActive(true);
slots[i].mode.gameObject.SetActive(true);
slots[i].background.gameObject.SetActive(true);
slots[i].interactive.gameObject.SetActive(true);
slots[i].used = true;
}
else
{
slots[i].filename.gameObject.SetActive(false);
slots[i].seed.gameObject.SetActive(false);
slots[i].score.gameObject.SetActive(false);
slots[i].background.gameObject.SetActive(true);
slots[i].interactive.gameObject.SetActive(true);
slots[i].background.sprite = empty_sprite;
slots[i].mode.gameObject.SetActive(false);
slots[i].used = false;
}
slots[i].loadingText.gameObject.SetActive(false);
}
private void setup_auto_button_slot(Gallery_Slot slot, headerStruct _rc)
{
if (_rc != null)
{
slot.seed.text = "Seed: " + _rc.seed;
slot.seed_value = _rc.seed;
slot.score.text = _rc.score.ToString();
slot.is_set_seed = _rc.runType > 0;
slot.used = true;
}
else
{
slot.seed.text = "";
slot.rc = null;
slot.used = false;
slot.score.text = "None Yet";
}
slot.loadingText.gameObject.SetActive(false);
}
private void setup_auto_button_slot(Gallery_Slot slot, recording_class _rc)
{
if (_rc != null)
{
slot.seed.text = "Seed: " + _rc.seed;
slot.seed_value = _rc.seed;
slot.score.text = _rc.score.ToString();
slot.is_set_seed = _rc.runType > 0;
slot.used = true;
}
else
{
slot.seed.text = "";
slot.rc = null;
slot.used = false;
slot.score.text = "None Yet";
}
slot.loadingText.gameObject.SetActive(false);
}
private async Task setupButtonsAsync()
{
buttonsDisabled = false;
headerStruct nrc = null;
for (int i = 0; i < slots.Count; i++)
{
int slotIndex = i;
string s = Application.persistentDataPath + "/save" + slotIndex + ".rply";
if (!File.Exists(s))
{
setup_button_slot(slotIndex, nrc);
continue;
}
int result2 = await read.isCurrentVersionAsync(s);
if (result2 != -1 && result2 <= 1)
{
if (result2 == 0)
{
MonoBehaviour.print(s);
await Task.Run(() => con.convertVersion0ToVersion1(s));
}
await Task.Run(() => read.checkRunName(s, "Replay " + slotIndex));
headerStruct result = await Task.Run(() => read.getRunInfo(s));
setup_button_slot(slotIndex, result);
}
}
string ss = Application.persistentDataPath + "/save-2.rply";
int num2 = -1;
if (File.Exists(ss))
{
num2 = await read.isCurrentVersionAsync(ss);
}
if (File.Exists(ss) && num2 == 0)
{
await Task.Run(() => con.convertVersion0ToVersion1(ss));
num2 = 1;
}
if (num2 == 1)
{
await Task.Run(() => read.checkRunName(ss, "(Auto) Personal Best"));
}
headerStruct pbResult = await Task.Run(() => read.getRunInfo(ss));
setup_auto_button_slot(pbSlot, pbResult);
string sss = Application.persistentDataPath + "/save-1.rply";
int num3 = -1;
if (File.Exists(sss))
{
num3 = await read.isCurrentVersionAsync(sss);
}
if (File.Exists(sss) && num3 == 0)
{
await Task.Run(() => con.convertVersion0ToVersion1(sss));
num3 = 1;
}
if (num3 == 1)
{
await Task.Run(() => read.checkRunName(sss, "(Auto) Last Run"));
}
headerStruct lastResult = await Task.Run(() => read.getRunInfo(sss));
setup_auto_button_slot(lastSlot, lastResult);
}
private void setupButtonsSeq()
{
buttonsDisabled = false;
headerStruct rc = null;
for (int i = 0; i < slots.Count; i++)
{
string text = Application.persistentDataPath + "/save" + i + ".rply";
if (!File.Exists(text))
{
setup_button_slot(i, rc);
continue;
}
int num = read.isCurrentVersion(text);
if (num != -1 && num <= 1)
{
if (num == 0)
{
MonoBehaviour.print(text);
con.convertVersion0ToVersion1(text);
}
read.checkRunName(text, "Replay " + i);
headerStruct runInfo = read.getRunInfo(text);
setup_button_slot(i, runInfo);
}
}
string text2 = Application.persistentDataPath + "/save-2.rply";
int num2 = -1;
if (File.Exists(text2))
{
num2 = read.isCurrentVersion(text2);
}
if (File.Exists(text2) && num2 == 0)
{
con.convertVersion0ToVersion1(text2);
num2 = 1;
}
if (num2 == 1)
{
read.checkRunName(text2, "(Auto) Personal Best");
}
setup_auto_button_slot(pbSlot, read.getRunInfo(text2));
string text3 = Application.persistentDataPath + "/save-1.rply";
int num3 = -1;
if (File.Exists(text3))
{
num3 = read.isCurrentVersion(text3);
}
if (File.Exists(text3) && num3 == 0)
{
con.convertVersion0ToVersion1(text3);
num3 = 1;
}
if (num3 == 1)
{
read.checkRunName(text2, "(Auto) Last Run");
}
setup_auto_button_slot(lastSlot, read.getRunInfo(text3));
}
private void disable_buttons()
{
buttonsDisabled = true;
for (int i = 0; i < slots.Count; i++)
{
slots[i].interactive.gameObject.SetActive(false);
}
}
private void enable_buttons()
{
buttonsDisabled = false;
for (int i = 0; i < slots.Count; i++)
{
slots[i].interactive.gameObject.SetActive(true);
}
}
private recording_class generate_rc(int position, bool mainThread = true)
{
recording_class recording_class2 = new recording_class();
int value = FsmVariables.GlobalVariables.GetFsmInt("Score").Value;
int seed = controller.seed;
bool flag = controller.isSetSeed();
recording_class2.score = value;
recording_class2.seed = seed;
recording_class2.run_name = "File " + position;
if (position == -2)
{
recording_class2.run_name = "(Auto) Personal Best";
}
if (position == -1)
{
recording_class2.run_name = "(Auto) Last Run";
}
bool customGame = Generation.instance.CustomGame;
if (flag)
{
recording_class2.runType = 1;
}
if (customGame)
{
recording_class2.runType = 2;
}
if (customGame & flag)
{
recording_class2.runType = 3;
}
if (!customGame && !flag)
{
recording_class2.runType = 0;
}
if (mainThread)
{
rec.fillInRC(recording_class2);
}
else
{
rec.fillInRCThreadVersion(recording_class2);
}
return recording_class2;
}
private recording_class read_path(string path)
{
MonoBehaviour.print("loading from: " + path);
BinaryFormatter binaryFormatter = new BinaryFormatter();
if (File.Exists(path))
{
MonoBehaviour.print("file exists");
try
{
FileStream fileStream = new FileStream(path, FileMode.Open);
recording_class result = binaryFormatter.Deserialize(fileStream) as recording_class;
fileStream.Close();
return result;
}
catch
{
return null;
}
}
MonoBehaviour.print("file does not exist");
return null;
}
private void save_file(int position, recording_class rc)
{
pending_file_loc = position;
pending_rc = rc;
name_change_prompt.SetActive(true);
nameField.text = "Replay " + (position + 1);
}
private async Task save_file_part2_async(int position, recording_class rc)
{
Gallery_Slot gs;
if (position < 0)
{
gs = ((position == -1) ? lastSlot : pbSlot);
setup_auto_button_slot(gs, (headerStruct)null);
}
else
{
gs = slots[position];
setup_button_slot(position, (headerStruct)null);
}
gs.loadingText.gameObject.SetActive(true);
if (!wordFilter.isWordSafe(rc.run_name))
{
rc.run_name = "Replay " + position;
}
string path = PERSISTANT_DATA_PATH + location_extionsion + position + ".rply";
try
{
await Task.Run(() => con.CreateVersion1FileFromRC(rc, path));
}
catch (Exception message)
{
UnityEngine.Debug.LogError(message);
}
if (pending_file_loc == position)
{
actions_container.transform.Find("Export").gameObject.SetActive(false);
if (saving && !saving_auto)
{
controller.Invoke("ShowGameOverScreen", 0.11f);
}
reload_slot_ui(position, rc);
}
gs.loadingText.gameObject.SetActive(false);
if (position < 0)
{
setup_auto_button_slot(gs, rc);
}
else
{
setup_button_slot(position, rc);
}
}
private void save_file_part2(int position, recording_class rc)
{
headerStruct rc2 = null;
Gallery_Slot gallery_Slot;
if (position < 0)
{
gallery_Slot = ((position == -1) ? lastSlot : pbSlot);
setup_auto_button_slot(gallery_Slot, rc2);
}
else
{
gallery_Slot = slots[position];
setup_button_slot(position, rc2);
}
gallery_Slot.loadingText.gameObject.SetActive(true);
if (!wordFilter.isWordSafe(rc.run_name))
{
rc.run_name = "Replay " + position;
}
string pathName = PERSISTANT_DATA_PATH + location_extionsion + position + ".rply";
try
{
con.CreateVersion1FileFromRC(rc, pathName);
}
catch (Exception message)
{
UnityEngine.Debug.LogError(message);
}
if (pending_file_loc == position)
{
actions_container.transform.Find("Export").gameObject.SetActive(false);
if (saving && !saving_auto)
{
controller.Invoke("ShowGameOverScreen", 0.11f);
}
reload_slot_ui(position, rc);
}
gallery_Slot.loadingText.gameObject.SetActive(false);
if (position < 0)
{
setup_auto_button_slot(gallery_Slot, rc);
}
else
{
setup_button_slot(position, rc);
}
}
public void nameChangeCallback()
{
pending_autorun_path = PERSISTANT_DATA_PATH + "/save" + pending_file_loc + ".rply";
name_change_prompt.SetActive(true);
}
public void galleryRunEnd()
{
player.stop_player();
gameMusic.Stop();
controller.runIsFromGallery = false;
gallery_window.SetActive(true);
exit_button.SetActive(false);
initialize_viewing_procedure(false);
main_menu_button.SetActive(true);
}
public recording_class getReplayedRC()
{
return slots[pending_file_loc].rc;
}
public void SaveLastRun(int autoType)
{
recorder.singleton.gatherRCGLobals();
saveLastRunAsync(autoType);
}
private async void saveLastRunAsync(int autoType)
{
Gallery_Slot gs = lastSlot;
string pathName = Application.persistentDataPath + "/save-1.rply";
if (autoType == -2)
{
gs = pbSlot;
pathName = Application.persistentDataPath + "/save-2.rply";
}
gs.rc = null;
setup_auto_button_slot(gs, gs.rc);
gs.loadingText.gameObject.SetActive(true);
notification.registerSaveAction();
recording_class rc = await Task.Run(() => generate_rc(autoType, false));
setup_auto_button_slot(gs, rc);
await Task.Run(() => con.CreateVersion1FileFromRC(rc, pathName, autoType));
notification.unregisterSaveAction();
}
private void saveLastRunSeq(int autoType)
{
Gallery_Slot gallery_Slot = lastSlot;
string pathName = Application.persistentDataPath + "/save-1.rply";
if (autoType == -2)
{
gallery_Slot = pbSlot;
pathName = Application.persistentDataPath + "/save-2.rply";
}
gallery_Slot.rc = null;
setup_auto_button_slot(gallery_Slot, gallery_Slot.rc);
gallery_Slot.loadingText.gameObject.SetActive(true);
recording_class rc = generate_rc(autoType, false);
setup_auto_button_slot(gallery_Slot, rc);
con.CreateVersion1FileFromRC(rc, pathName, autoType);
}
public void saveAutoRun()
{
saving_auto = true;
if (pending_file_loc == -1)
{
pending_autorun_oldname = "(Auto) Last Run";
pending_autorun_path = Application.persistentDataPath + "/save-1.rply";
}
else
{
pending_autorun_oldname = "(Auto) Personal Best";
pending_autorun_path = Application.persistentDataPath + "/save-2.rply";
}
initialize_saving_procedure();
}
public void cancelSaveClicked()
{
saving_instructions.SetActive(false);
set_pending_file(pending_file_loc);
if (saving && !saving_auto)
{
controller.Invoke("ShowGameOverScreen", 0.2f);
}
saving = false;
saving_auto = false;
}
public void nameChangeButtonClicked()
{
if (!wordFilter.isWordSafe(nameField.text))
{
badWordObj.SetActive(true);
return;
}
informationPannel.transform.Find("Name").GetChild(0).GetComponent<Text>().text = nameField.text;badWordObj.SetActive(false);
name_change_prompt.SetActive(false);
pending_autorun_name = nameField.text;
if (!saving_auto && string.IsNullOrEmpty(pending_autorun_path))
{
pending_rc.run_name = nameField.text;
}
nameField.text = "";
nameChangeButtonClickedAsyncPart();
}
private async Task nameChangeButtonClickedAsyncPart()
{
notification.registerSaveAction();
int myPendingFileLoc = pending_file_loc;
string myPendingAutorunPath = pending_autorun_path;
string myPendingAutorunName = pending_autorun_name;
string myPendingAutorunOldName = pending_autorun_oldname;
recording_class pending_rc_local = pending_rc;
bool saving_auto_local = saving_auto;
if (!saving_auto_local && string.IsNullOrEmpty(myPendingAutorunPath))
{
await save_file_part2_async(myPendingFileLoc, pending_rc_local);
}
else
{
if (!saving_auto_local)
{
await Task.Run(() => read.changeRunName(myPendingAutorunPath, myPendingAutorunName));
}
else
{
await Task.Run(() => read.saveAutoRun(myPendingAutorunPath, PERSISTANT_DATA_PATH + "/save" + myPendingFileLoc + ".rply", myPendingAutorunName, myPendingAutorunOldName));
}
headerStruct result = await Task.Run(() => read.getRunInfo(PERSISTANT_DATA_PATH + "/save" + myPendingFileLoc + ".rply"));
setup_button_slot(myPendingFileLoc, result);
reload_slot_ui(myPendingFileLoc, null);
}
if (myPendingFileLoc == pending_file_loc)
{
set_pending_file(myPendingFileLoc);
}
pending_autorun_path = "";
pending_autorun_name = "";
pending_autorun_oldname = "";
notification.unregisterSaveAction();
}
private void nameChangeButtonClickedPart()
{
int num = pending_file_loc;
string text = pending_autorun_path;
string newName = pending_autorun_name;
string oldName = pending_autorun_oldname;
recording_class rc = pending_rc;
if (!saving_auto && string.IsNullOrEmpty(text))
{
save_file_part2(num, rc);
}
else
{
if (!saving_auto)
{
read.changeRunName(text, newName);
}
else
{
read.saveAutoRun(text, PERSISTANT_DATA_PATH + "/save" + num + ".rply", newName, oldName);
}
headerStruct runInfo = read.getRunInfo(PERSISTANT_DATA_PATH + "/save" + num + ".rply");
setup_button_slot(num, runInfo);
reload_slot_ui(num, null);
text = string.Empty;
}
if (num == pending_file_loc)
{
set_pending_file(num);
}
pending_autorun_path = "";
pending_autorun_name = "";
pending_autorun_oldname = "";
}
public void nameChangeCancel()
{
badWordObj.SetActive(false);
name_change_prompt.SetActive(false);
buttonsDisabled = false;
if (saving)
{
if (saving_auto)
{
pending_file_loc = (pending_autorun_oldname.Equals("(Auto) Last Run") ? (-1) : (-2));
}
else
{
pending_file_loc = -3;
}
show_saving_actions();
}
else
{
set_pending_file(pending_file_loc);
}
}
public void deletePBRun()
{
try
{
File.Delete(Application.persistentDataPath + location_extionsion + "-2.rply");
}
catch
{
}
}
	public void SwitchToReplayTab(Transform tab)
	{
		Color normalColor = new Color(255f, 255f, 255f);
		Color normalColor2 = new Color(0f, 0f, 0f);
		ColorBlock colors = tab.GetComponent<Button>().colors;
		colors.normalColor = normalColor2;
		if (tab.GetComponent<Button>().colors != colors)
		{
			return;
		}
		for (int i = 0; i < tab.parent.childCount; i++)
		{
			Button component = tab.parent.GetChild(i).GetComponent<Button>();
			component.colors = colors;
			component.transform.GetChild(1).gameObject.SetActive(false);
		}
		colors.normalColor = normalColor;
		tab.GetComponent<Button>().colors = colors;
		tab.GetChild(1).gameObject.SetActive(true);
		initialize_viewing_procedure();
	}
}