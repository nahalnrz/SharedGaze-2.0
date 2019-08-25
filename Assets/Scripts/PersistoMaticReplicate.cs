
using UnityEngine;



public class PersistoMaticReplicate : MonoBehaviour
{
#if UNITY_EDITOR || UNITY_WSA_10_0
    public string ObjectAnchorStoreName;
    UnityEngine.XR.WSA.Persistence.WorldAnchorStore anchorStore;
#endif
    public bool Placing = false;
    public bool logVal;
    public bool stateVal;

#if UNITY_EDITOR || UNITY_WSA_10_0
    void Start()
    {
        Debug.Log("WorldAnchorStore.GetAsync()");
        UnityEngine.XR.WSA.Persistence.WorldAnchorStore.GetAsync(AnchorStoreReady);
    }

    void AnchorStoreReady(UnityEngine.XR.WSA.Persistence.WorldAnchorStore store)
    {
        anchorStore = store;
        Placing = true;

        Debug.Log("looking for " + ObjectAnchorStoreName);
        string[] ids = anchorStore.GetAllIds();
        for (int index = 0; index < ids.Length; index++)
        {
            Debug.Log(ids[index]);
            if (ids[index] == ObjectAnchorStoreName)
            {
                UnityEngine.XR.WSA.WorldAnchor wa = anchorStore.Load(ids[index], gameObject);
                Placing = false;
                break;
            }
        }
    }
    
    void Update()
    {
        if (Placing)
        {
            foreach (Renderer r in gameObject.GetComponentsInChildren<Renderer>())
                r.enabled = true;
        }
        else
        {
            foreach (Renderer r in gameObject.GetComponentsInChildren<Renderer>())
                r.enabled = false;
        }

        if (Input.GetKeyDown(KeyCode.S))
        {
            OnSelect();
        }
    }
#endif

#if UNITY_EDITOR || UNITY_WSA_10_0
    void OnSelect()
    {
        if (anchorStore == null)
        {
            Debug.Log("in null");
            return;

        }

        if (Placing)
        {
            UnityEngine.XR.WSA.WorldAnchor attachingAnchor = gameObject.AddComponent<UnityEngine.XR.WSA.WorldAnchor>();
            if (attachingAnchor.isLocated)
            {
                Debug.Log("Saving persisted position immediately");
                bool saved = anchorStore.Save(ObjectAnchorStoreName, attachingAnchor);
                Debug.Log("saved: " + saved);
            }
            else
            {
                attachingAnchor.OnTrackingChanged += AttachingAnchor_OnTrackingChanged;
            }
        }
        else
        {
            UnityEngine.XR.WSA.WorldAnchor anchor = gameObject.GetComponent<UnityEngine.XR.WSA.WorldAnchor>();
            if (anchor != null)
            {
                DestroyImmediate(anchor);
            }

            string[] ids = anchorStore.GetAllIds();
            for (int index = 0; index < ids.Length; index++)
            {
                Debug.Log(ids[index]);
                if (ids[index] == ObjectAnchorStoreName)
                {
                    bool deleted = anchorStore.Delete(ids[index]);
                    Debug.Log("deleted: " + deleted);
                    break;
                }
            }
        }

        Placing = !Placing;
    }
#endif

#if UNITY_EDITOR || UNITY_WSA_10_0
    private void AttachingAnchor_OnTrackingChanged(UnityEngine.XR.WSA.WorldAnchor self, bool located)
    {
        if (located)
        {
            stateVal = true;
            Debug.Log("Saving persisted position in callback");
            bool saved = anchorStore.Save(ObjectAnchorStoreName, self);
            Debug.Log("saved: " + saved);
            self.OnTrackingChanged -= AttachingAnchor_OnTrackingChanged;
        }
        else {
            stateVal = false;
        }
    }
#endif

    public void TogglePlacing()
    {
#if UNITY_EDITOR || UNITY_WSA_10_0
        OnSelect();
        Debug.Log("in toggle placing");
#endif
    }


}

