using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using Newtonsoft.Json;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;

public class UpdateManager : MonoBehaviour
{
    [SerializeField] private Image notification;
    [SerializeField] private TMP_Text notiftext;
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
            notiftext.text = $"We failed to connect. Check your internet and try again, if you wanna. (COMPLICATED STUFF ALERT!) The error: {www.error}";
        }
        else
        {
            Dictionary<string, object> kvp = JsonConvert.DeserializeObject<Dictionary<string, object>>(www.downloadHandler.text);
            kvp.TryGetValue("name", out object name);
            print(name.ToString());

            if(name.ToString() != Application.version)
            {
                notiftext.text = "Hey! I noticed your version doesn't match the latest version available. You should consider running the installer script to update it!";
            }
            else
            {
                notiftext.text = "You're up to date.";
            }
        }
        notiftext.ForceMeshUpdate();
        notification.rectTransform.sizeDelta = new(notiftext.bounds.size.x, notification.rectTransform.sizeDelta.y);
        www.Dispose();
        // I HATE IT I HATE IT I HATE IT I HATE IT I HATE IT I HATE IT I HATE IT I HATE IT I FUCKING HATE THIS FEEELING
        // I think I'm tired.
        // 1/1/27 12:43am
    }
    
    private float t = 0;
    private float t2 = 0;
    private bool done = false;
    void Update()
    {
        if(done) return;
        notification.transform.position = new(20, 20);
        notification.rectTransform.sizeDelta = new(notiftext.bounds.size.x + 40, notification.rectTransform.sizeDelta.y);
        if(t > 5 && t2 >= 0.05f)
        {
            t2 = 0f;
            if(notiftext.text.Length > 0)
            {
                notiftext.text = notiftext.text[..(notiftext.text.Length-1)];
                notification.rectTransform.sizeDelta = new(notiftext.bounds.size.x, notification.rectTransform.sizeDelta.y);
            } else
            {
                Destroy(notification.gameObject);
                Destroy(gameObject);
                done = true;
            }
        }
        t += Time.deltaTime;
        t2 += Time.deltaTime;
    }
}