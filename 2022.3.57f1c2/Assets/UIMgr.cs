using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UIMgr : MonoBehaviour
{
    public static UIMgr instance;
    public GameObject introPanel;
    public TextMeshProUGUI introText;
    void Awake()
    {
        instance = this;
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
