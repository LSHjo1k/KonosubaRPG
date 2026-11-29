using UnityEngine;

public class PanelController : MonoBehaviour
{
    // 인스펙터 창에서 제어할 패널을 연결할 변수
    public GameObject targetPanel;

    // 1. 패널 켜기 (열기 버튼용)
    public void OpenPanel()
    {
        if (targetPanel != null)
        {
            targetPanel.SetActive(true);
        }
    }

    // 2. 패널 끄기 (닫기 X 버튼용)
    public void ClosePanel()
    {
        if (targetPanel != null)
        {
            targetPanel.SetActive(false);
        }
    }

    // 3. 패널 켜기/끄기 토글 (버튼 하나로 켰다 껐다 할 때)
    public void TogglePanel()
    {
        if (targetPanel != null)
        {
            bool isActive = targetPanel.activeSelf;
            targetPanel.SetActive(!isActive);
        }
    }
}