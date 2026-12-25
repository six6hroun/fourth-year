#include <Constants.au3>
#include <WinAPIConv.au3>

_Example()
Exit

Func _Example()
	Local $class="[CLASS:WindowsForms10.Window.8.app.0.378734a_r3_ad1]"
	WinWaitActive($class)
	Local $hWnd = WinGetHandle($class)
    Local $tPoint = DllStructCreate("int X;int Y")
	_WinAPI_ClientToScreen($hWnd, $tPoint)
	Local $XX = DllStructGetData($tPoint, "X")
	Local $YY = DllStructGetData($tPoint, "Y")

	MouseMove($XX + 16, $YY + 32)
	Sleep("100")
	MouseClick ("left")
	Sleep("100")

	MouseMove($XX + 426, $YY + 220 + 48)
	Sleep("100")
	MouseDown("left")
	Sleep("100")
	MouseMove($XX + 426, $YY + 120 + 48)
	Sleep("100")
	MouseUp("left")
	
	MouseMove($XX + 16, $YY + 32)
	Sleep("100")
	MouseClick ("left")
	Sleep("100")
	
	MouseMove($XX + 426, $YY + 220 + 48)
	Sleep("100")
	MouseDown("right")
	Sleep("100")
	MouseMove($XX + 426, $YY + 120 + 48)
	Sleep("100")
	MouseUp("right")
	
EndFunc