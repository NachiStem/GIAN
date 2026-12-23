using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class UpdateManager : MonoBehaviour
{
    void Start()
    {
        StartCoroutine(GetLatestVersionInfo());
    }


    IEnumerator GetLatestVersionInfo()
    {
        UnityWebRequest www = UnityWebRequest.Get("https://api.github.com/repos/NachiStem/GIAN/releases/latest");
        yield return www.SendWebRequest();

        if(www.result != UnityWebRequest.Result.Success)
        {
            print(www.error);
        }
        else
        {
            print(www.downloadHandler.text);

            byte[] result = www.downloadHandler.data;
        }
    }
}