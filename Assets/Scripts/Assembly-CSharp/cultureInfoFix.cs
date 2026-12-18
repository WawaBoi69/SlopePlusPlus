using System.Globalization;
using UnityEngine;

public class cultureInfoFix : MonoBehaviour
{
	private void Start()
	{
		CultureInfo obj = (CultureInfo)CultureInfo.CurrentCulture.Clone();
		obj.NumberFormat.CurrencyDecimalSeparator = ".";
		CultureInfo.CurrentCulture = obj;
	}
}
