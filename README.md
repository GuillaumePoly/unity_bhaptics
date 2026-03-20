# Research for haptics in laser dance using bHaptics
This research is meant for project that will not use the bHaptics internal event system. Projects that wants full control over each singular motor.

### Setting up Bhaptics in Unity
(used version 2022.3.62f3) 


#### Setup Requirements

##### Windows: 

- **[BhapticsPlayer](https://sdk-apis.bhaptics.com/api/v1/release-files/download-latest-by-application-name?name=bHapticsPlayer)**
- [Bhaptics Haptics Plugin](https://assetstore.unity.com/packages/tools/integration/bhaptics-haptic-plugin-76647)**
- Making/Having an account on **Bhaptics Developper**

1. Turn on your Bhaptic device<br>
2. Connect it via bluetooth using BhapticsPlayer

##### Mac: 

- **BhapticsPlayer** app on your phone
- [Bhaptics Haptics Plugin](https://assetstore.unity.com/packages/tools/integration/bhaptics-haptic-plugin-76647)**
- Making/Having an account on **Bhaptics Developper**

1. Turn on your Bhaptic device
2. Connect it via BhapticsPlayer app through your phone
3. Go to the hub tab and press play (your computer and phone have to be on the same network)

--------------------------------------------------------------------------------

##### On Bhaptics Developper:
1. Create an app in the events tab 
2. create an event, give it a category and name and press ok.
3. In the API key tab create an API key
4. On top right press Deploy
5. Go in the current app setting (leave that open)

#### For easy setup in Unity, with the Bhaptics Haptics Plugin installed:
1. Alt + B
2. Fill in App ID and API with what’s in the settings in your app
3. Drag and drop the prefab called [bhaptics] located Bhaptics -> SDK2 -> Prefabs, in your scene.

### Now everything is connected, here are some helpful functions imo:

//to make the haptic motors vibrate singularly<br>
**void BhapticsLibrary.PlayMotors(int positionType, int[] motors, float miliseconds)**

**positionType**: is the map of motors, , which bhaptics product you’re using, for this function you need to cast PositionType as an int<br>
**motors**: an int array where each value is the intensity of the motorvibration and the index is the position on the bhaptic device<br>
**millisecond**: the length of the vibration ( should be above 100) but keep it low if you calling this in update<br>

//returns true if there are more than zero connected devices<br>
**bool BhapticsLibrary.IsConnect(PositionType positionType)**

**positionType**: is the map of motors, which bhaptics product you’re using

### Other games Bhaptics uses
*we’ll just talk about games that have Bhaptics implement natively, other games needs mods to work
 properly and those needs to be players on a computer.

For using bHaptics directly on an quest you’ll need to download bHaptics player from the metastore

#### Games with direct use of the bHaptics
Some games are just plug’n’play. You start the game with you gear already paired in bluetooth
and your gear will just work. 

**blade & sorcery** works like this.
 
#### Games with a setting to enable/disable bHaptics
In those games even if you gear is connected you’ll have to go in the setting and enable it.

**Nock: Bow + Arrow Soccer** is an example for this


#### Use cases:
In general use cases are extremely similar. I’ll give some examples:
- recoil when firing a gun (big vibration on arm shoulders and back)
- feedback when grabbing/touching objects (soft vibration on arms/shoulder)
- fall damage (strong vibration at the bottom of the gear)
- healing feedback (wave effect from down top up)
- getting hit by anything (located vibration based on the hitting position)
- general ui feedback (creative vibration patterns towards the whole gear)



