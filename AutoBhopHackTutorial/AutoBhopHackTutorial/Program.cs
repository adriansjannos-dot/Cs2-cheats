using Swed64;
using System.Runtime.InteropServices;


// Init memory class
Swed swed = new Swed("cs2");

// craete some constants

// hokey
const int SPACE_BAR = 0x20;

// character state
const uint STANDING = 65665;
const uint CROUCHING = 65557;

// +JUMP and -jump
const uint PLUS_JUMP = 65537;
const uint MINUS_JUMP = 256;

// can do static offsets outside of the bhop loop

IntPtr client = swed.GetModuleBase("client.dll");
IntPtr forceJumpAddress = client + 0x2099510;

// bhop loop

while (true)
{
    IntPtr playerPawnAddress = swed.ReadPointer(client, 0x23A9118);
    uint fFlag = swed.ReadUInt(playerPawnAddress, 0x3F4);



    if (GetAsyncKeyState(SPACE_BAR) < 0)
    {
        if (fFlag == STANDING || fFlag == CROUCHING)
        {
            Thread.Sleep(1);

            swed.WriteUInt(forceJumpAddress, PLUS_JUMP);
        }
        else
        {
            swed.WriteUInt(forceJumpAddress, MINUS_JUMP);
        }
    }
    Thread.Sleep(5);
}

// imports

[DllImport("user32.dll")]
static extern short GetAsyncKeyState(int vKey);


