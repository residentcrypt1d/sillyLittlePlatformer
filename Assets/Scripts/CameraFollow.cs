using UnityEngine;

public class CameraFollow : MonoBehaviour
{
 public Transform playerTrans;
 public Vector3 offset;
 public float smoothSpeed = 1f;

 private void LateUpdate() // will happen after update
 {
  Vector3 desiredPos = playerTrans.position + offset;
  Vector3 smoothPos = Vector3.Lerp(transform.position, desiredPos, smoothSpeed * Time.deltaTime);
  transform.position = smoothPos;
 }
}
