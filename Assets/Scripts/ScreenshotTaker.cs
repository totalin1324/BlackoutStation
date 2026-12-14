using System.IO;
using UnityEngine;

// F12를 누르면 Game 뷰 해상도 그대로 PNG를 저장한다 (포스터용)
// 저장 위치: 프로젝트 폴더/Screenshots
public class ScreenshotTaker : MonoBehaviour
{
    public KeyCode captureKey = KeyCode.F12;
    public string folderName = "Screenshots";

    void Update()
    {
        if (Input.GetKeyDown(captureKey))
        {
            string folder = Path.Combine(Application.dataPath, "..", folderName);
            Directory.CreateDirectory(folder);

            string fileName = "shot_" + System.DateTime.Now.ToString("HHmmss") + ".png";
            string path = Path.Combine(folder, fileName);

            ScreenCapture.CaptureScreenshot(path);
            Debug.Log("스크린샷 저장: " + path + " (" + Screen.width + "x" + Screen.height + ")");
        }
    }
}
