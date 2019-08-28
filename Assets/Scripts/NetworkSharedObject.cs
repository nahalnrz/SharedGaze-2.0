using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class NetworkSharedObject : NetworkBehaviour {

    private void FixedUpdate() {

        if (!GameObject.Find("NetworkManager").GetComponent<NetworkManager_Custom>().isClient) {

            Transform VHObject = GameObject.Find("VirtualHumanObject").GetComponent<Transform>();
            RpcSendVHPose(VHObject.position, VHObject.rotation);

            Transform VHPartner = GameObject.Find("VHPartner").GetComponent<Transform>();
            RpcSendPartnerPose(VHPartner.position, VHPartner.rotation);

            Transform User = GameObject.Find("User").GetComponent<Transform>();
            RpcSendUserPose(User.position, User.rotation);

            Transform dummyObject = GameObject.Find("dummyObject").GetComponent<Transform>();
            RpcSendDummyPose(dummyObject.position, dummyObject.rotation);

            Transform VH0 = GameObject.Find("VH0").GetComponent<Transform>();
            RpcSendVH0Pose(VH0.position, VH0.rotation);

            Transform VH1 = GameObject.Find("VH1").GetComponent<Transform>();
            RpcSendVH1Pose(VH1.position, VH1.rotation);

            Transform VH2 = GameObject.Find("VH2").GetComponent<Transform>();
            RpcSendVH2Pose(VH2.position, VH2.rotation);

            Transform VH3 = GameObject.Find("VH3").GetComponent<Transform>();
            RpcSendVH3Pose(VH3.position, VH3.rotation);

            Transform VH4 = GameObject.Find("VH4").GetComponent<Transform>();
            RpcSendVH4Pose(VH4.position, VH4.rotation);

            Transform VH5 = GameObject.Find("VH5").GetComponent<Transform>();
            RpcSendVH5Pose(VH5.position, VH5.rotation);

            Transform VH6 = GameObject.Find("VH6").GetComponent<Transform>();
            RpcSendVH6Pose(VH6.position, VH6.rotation);

            Transform VH7 = GameObject.Find("VH7").GetComponent<Transform>();
            RpcSendVH7Pose(VH7.position, VH7.rotation);

            Transform VH8 = GameObject.Find("VH8").GetComponent<Transform>();
            RpcSendVH8Pose(VH8.position, VH8.rotation);


            return;
        }
        else {
            if (Camera.main) {
                CmdSendClientPose(Camera.main.transform.position, Camera.main.transform.rotation);
            }

            //GameObject partnerHead = GameObject.Find("pHead");
            //if (partnerHead)
            //{
            //    CmdSendPartnerHeadPose(partnerHead.transform.position, partnerHead.transform.rotation);
            //}
            GameObject anchorObj = GameObject.Find("anchorObj");
            if (anchorObj)
            {
                CmdSendAnchorPoseLog(anchorObj.transform.position, anchorObj.transform.rotation);
                CmdSendAnchorPose(anchorObj.transform.position, anchorObj.transform.rotation);
                //CmdSendPlacingState(anchorObj.GetComponent<PersistoMaticReplicate>().Placing);
                //CmdSendLocatedState(anchorObj.GetComponent<PersistoMaticReplicate>().stateVal);
            }
            //Transform targetHead = GameObject.Find("User").GetComponent<LineRendererScriptNew>().targetTransform;
            //if (targetHead) {
            //    CmdSendTargetPose(targetHead.position, targetHead.rotation);
            //}
        }

    }

    public void MessageToClient(String _msg) {
        RpcMessageCarrier(_msg);
    }
    public void MessagefromClient(String _msg) {
        CmdMessageCarrier(_msg);
    }



    [ClientRpc]
    public void RpcMessageCarrier(String methodName) {
        GameObject userObject = GameObject.FindGameObjectWithTag("user");
        userObject.SendMessage(methodName);
    }
    [Command]
    public void CmdMessageCarrier(String methodName) {
        GameObject userObject = GameObject.FindGameObjectWithTag("user");
        userObject.SendMessage(methodName);
    }


    [Command]
    public void CmdSendClientPose(Vector3 pos, Quaternion rot) {
        GameObject.Find("userTransform").transform.position = pos;
        GameObject.Find("userTransform").transform.rotation = rot;
    }
    [Command]
    public void CmdSendPartnerHeadPose(Vector3 pos, Quaternion rot)
    {
        GameObject.Find("partnerTransform").transform.position = pos;
        GameObject.Find("partnerTransform").transform.rotation = rot;
    }
    [Command]
    public void CmdSendAnchorPose(Vector3 pos, Quaternion rot)
    {
        GameObject.Find("anchorObj").transform.position = pos;
        GameObject.Find("anchorObj").transform.rotation = rot;
    }
    [Command]
    public void CmdSendAnchorPoseLog(Vector3 pos, Quaternion rot)
    {
        GameObject.Find("anchorTransform").transform.position = pos;
        GameObject.Find("anchorTransform").transform.rotation = rot;
    }
    [Command]
    public void CmdSendPlacingState(bool placingValue)
    {
        GameObject.Find("anchorObj").GetComponent<PersistoMaticReplicate>().logVal = placingValue;
    }
    [Command]
    public void CmdSendLocatedState(bool located)
    {
        GameObject.Find("anchorObj").GetComponent<PersistoMaticReplicate>().stateVal = located;
    }
    [Command]
    public void CmdSendTargetPose(Vector3 pos, Quaternion rot) {
        GameObject.Find("targetTransform").transform.position = pos;
        GameObject.Find("targetTransform").transform.rotation = rot;
    }

    [ClientRpc]
    public void RpcSendVHPose(Vector3 pos, Quaternion rot) {
        GameObject.Find("VirtualHumanObject").transform.position = pos;
        GameObject.Find("VirtualHumanObject").transform.rotation = rot;
    }
    [ClientRpc]
    public void RpcSendPartnerPose(Vector3 pos, Quaternion rot) {
        GameObject.Find("VHPartner").transform.position = pos;
        GameObject.Find("VHPartner").transform.rotation = rot;
    }
    [ClientRpc]
    public void RpcSendUserPose(Vector3 pos, Quaternion rot) {
        GameObject.Find("User").transform.position = pos;
        GameObject.Find("User").transform.rotation = rot;
    }
    [ClientRpc]
    public void RpcSendDummyPose(Vector3 pos, Quaternion rot) {
        GameObject.Find("dummyObject").transform.position = pos;
        GameObject.Find("dummyObject").transform.rotation = rot;
    }

    [ClientRpc]
    public void RpcSendVH0Pose(Vector3 pos, Quaternion rot)
    {
        GameObject.Find("VH0").transform.position = pos;
        GameObject.Find("VH0").transform.rotation = rot;
    }

    [ClientRpc]
    public void RpcSendVH1Pose(Vector3 pos, Quaternion rot)
    {
        GameObject.Find("VH1").transform.position = pos;
        GameObject.Find("VH1").transform.rotation = rot;
    }
    [ClientRpc]
    public void RpcSendVH2Pose(Vector3 pos, Quaternion rot)
    {
        GameObject.Find("VH2").transform.position = pos;
        GameObject.Find("VH2").transform.rotation = rot;
    }
    [ClientRpc]
    public void RpcSendVH3Pose(Vector3 pos, Quaternion rot)
    {
        GameObject.Find("VH3").transform.position = pos;
        GameObject.Find("VH3").transform.rotation = rot;
    }
    [ClientRpc]
    public void RpcSendVH4Pose(Vector3 pos, Quaternion rot)
    {
        GameObject.Find("VH4").transform.position = pos;
        GameObject.Find("VH4").transform.rotation = rot;
    }
    [ClientRpc]
    public void RpcSendVH5Pose(Vector3 pos, Quaternion rot)
    {
        GameObject.Find("VH5").transform.position = pos;
        GameObject.Find("VH5").transform.rotation = rot;
    }
    [ClientRpc]
    public void RpcSendVH6Pose(Vector3 pos, Quaternion rot)
    {
        GameObject.Find("VH6").transform.position = pos;
        GameObject.Find("VH6").transform.rotation = rot;
    }
    [ClientRpc]
    public void RpcSendVH7Pose(Vector3 pos, Quaternion rot)
    {
        GameObject.Find("VH7").transform.position = pos;
        GameObject.Find("VH7").transform.rotation = rot;
    }
    [ClientRpc]
    public void RpcSendVH8Pose(Vector3 pos, Quaternion rot)
    {
        GameObject.Find("VH8").transform.position = pos;
        GameObject.Find("VH8").transform.rotation = rot;
    }

    [ClientRpc]
    public void RpcSendVHIndex(int index) {
        GameObject.Find("User").GetComponent<LineRendererScriptNew>().setTargetClient(index);
    }
    [ClientRpc]
    public void RpcSendZarray(float[] zArray) {
        GameObject.Find("User").GetComponent<LineRendererScriptNew>().zArray = zArray;
    }
    [ClientRpc]
    public void RpcSendSpeedVals(int rndDir, int rndHolder) {
        GameObject.Find("User").GetComponent<LineRendererScriptNew>().updateSpeedClient(rndDir, rndHolder);
    }

    //This is the Rpc call of the changePos() function that does the change pos on the client side, this is only for the virtual human object
    [ClientRpc]
    public void RpcChangePos(Vector3 vect) {
        Transform catTransform = GameObject.Find("VirtualHumanObject").transform;
        catTransform.Translate(vect);
    }

    //This is the Rpc call of the changeRot() function that does the change pos on the client side
    [ClientRpc]
    public void RpcChangeRot(Vector3 vect) {
        Transform catTransform = GameObject.Find("VirtualHumanObject").transform;
        catTransform.Rotate(vect);
    }

    // This is same as the RpcChangePos() but it's for anchor, you technically can have one function that checks what is the target object and the changes the position instead of having two separate functions
    [ClientRpc]
    public void RpcChangePosAnchor(Vector3 vect) {
        Transform anchorTransform = GameObject.Find("anchorObj").transform;
        anchorTransform.Translate(vect);

    }
    // This is same as the RpcChangeRot() but it's for anchor, you technically can have one function that checks what is the target object and the changes the rotatio instead of having two separate functions
    [ClientRpc]
    public void RpcChangeRotAnchor(Vector3 vect) {
        Transform anchorTransform = GameObject.Find("anchorObj").transform;
        anchorTransform.Rotate(vect);
    }
    [ClientRpc]
    public void RpcSendVHSpeed(int j, float speed) {
        GameObject.Find("VH" + j.ToString()).GetComponent<Agent>().moveSpeed = speed;
    }

    //This is the Rpc call that sends the request for toggling the value for the placing boolean

    [ClientRpc]
    public void RpcAddAnchor()
    {
        GameObject anchorObj = GameObject.Find("anchorObj");
        if (anchorObj.GetComponent<PersistoMaticReplicate>().Placing)
        {
            anchorObj.GetComponent<PersistoMaticReplicate>().TogglePlacing();

        }
    }
    //This is the Rpc call that sends the request for toggling the value for the placing boolean
    [ClientRpc]
    public void RpcRemoveAnchor()
    {
        GameObject anchorObj = GameObject.Find("anchorObj");
        if (!anchorObj.GetComponent<PersistoMaticReplicate>().Placing)
        {
            anchorObj.GetComponent<PersistoMaticReplicate>().TogglePlacing();
        }
    }

    //[ClientRpc]
    //public void RpcSendTargetPose(Vector3 pos, Quaternion rot)
    //{

    //    GameObject.Find("Target").transform.position = pos;
    //    GameObject.Find("Target").transform.rotation = rot;
    //}

}

