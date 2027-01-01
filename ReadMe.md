
[![Build Status](https://github.com/hexawyz/Exo/actions/workflows/build.yml/badge.svg)](https://github.com/hexawyz/Exo/actions/workflows/build.yml)

# [Exo](https://exo-app.io)

Exo is the exoskeleton for your Windows computer and where you will find all your devices.

![Screenshot of Exo UI](https://exo-app.io/images/Screenshot-Exo-Home.png)

Exo allows controlling or monitoring Mouses, Keyboards, Monitors, Fans, Sensors, AIO, RGB lighting, etc.

The project was started out of spite for all the client-side "drivers" for devices, often consuming unimaginable amounts of RAM and CPU.
The goal of Exo is, as such, to replace all of these tools in a single service that will be more stable, consume a relatively small memory footprint, with a low CPU overhead.

To support this vision, Exo is designed to be as modular as possible, and device support is provided through dynamically-loaded plugins that can be added or removed as needed.
To be as light **and** reliable as possible, Exo is implemented as a background service, that will start early enough during the boot process to restore settings before user logon.
There will be no heavy Electron-based or CEF-based UI holding you back. The main UI is loaded purely on demand and built on top of WinUI3, AOT-compiled, to give you the expected modern look in the most performant way possible.

⚠️ While the project is quite stable (I have been daily driving this for more than two years without any major problems 🙂), the project remain in development.
Some features that I want to implement may still be missing due to lack of time, and of course, many devices may either not be supported or not enabled.
You can check the list of (known) supported devices at https://exo-app.io/devices.html.
All the devices listed will have some or all of their hardware features exposed by Exo in some form or another.
I encourage you strongly to give it a try and contribute a few drivers for the devices you care about. Exo will take care of the rest.

ℹ️ In order to avoid communicating with a device that is incompatible, most device plugins explicit encode the list of supported device in the code.
While this means that some of your devices that could already be supported won't show up, it is very easy to change in the code.
If you believe one of your device could already be supported case, adding support for may be relatively be easy, but it will have to be tested on your side to validate that nothing is broken.

💡 If you want to request support for a device, or if you believe one of your devices should already be supported by the code, please make this known by opening an issue.
Contributions of support for new devices will also be appreciated.

For more details about the UI, go to https://exo-app.io

# Why

A lot of devices sold today, from mouses to RGB controllers and monitors, often provide features that can't be accessed directly at the OS level.
This is fine, but those device require drivers and/or applications to provide their useful features to you.

When these apps exist, they are too often presented as client-side applications that are at the very minimum bloated, often unoptimized. Too often will you be presented with a large software suite of features you will never need or use, only because you needed one small feature.

Other than being consuming a huge chunk of your RAM for no good reason and slowing down your system, those applications are often somewhat unstable and can have undesired behavior such as random updates or invisible crashes.
Dou you really need to have 5 unstable chrome processes in the background just to manage your mouse at most a few times in the week?
I personally don't think so.

Exo is designed so that you can get the support for all your devices, in the most extensive way possible, where it makes sense, but also in the simplest and least intrusive way possible.
That is because the goal of Exo is to stay in the background and be invisible to you when you don't actively need any of the features.
Exo won't make suspicious HTTP requests in the background, won't run chunks of code when you didn't request anything and nothing happened, won't disturb you begging for updates, won't* crash on you, won't write logs to disk every second, won't hog your RAM for a single device, and won't hog your CPU.
Exo will strive to do exactly nothing. Of course, responding to device events or supporting the UI will consume more CPU, but I challenge you to find a significant impact compared to the equivalent software you would need to run.
On the right configuration, Exo could save you 1~2% CPU.

Exo is designed and architected exactly with these goals in mind, and aims to provide a Windows service that will detect and operate on your device by being mindful of system resources.
In terms of memory usage, you can expect about 15MB to 40MB of active physical memory, sometimes way less over long periods of time. This while being connected to and tracking multiple heterogeneous devices in the background.
It goes without saying that, even if or when Exo's memory is not the lowest possible (compared to a supposed solution in C++ or Rust, for example), having **everything** managed within a single process whose resource consumption remains relatively low, is a huge advantage compared to running one costly process per device.
Furthermore, the choice of C# makes adding a driver for your own device very easy, at least the easiest it can be.

Current focus is on exposing passive hardware features, which is basically CPU free after the service has been initialized.
Every software-based feature that we add will be 100% optional, as you should be able to *decide* how your CPU resources are spent.
One example of software-based feature that is present (and optional) today is software cooling curves.
Unless your device doesn't support an automatic cooling mode or a hardware cooling curve, Exo will need to spend 0% of CPU to update the cooling power of the device.

*Won't crash: That of course, cannot be an absolute promise, but having battle-tested Exo for years now, it is very stable. Of course, a few bugs certainly remain but not of that kind.

# Supported features

Exo currently support the following features, provided that there is a custom driver to expose the features of your device in the service:

* Overlay notifications
	* Some of the other features will push notifications that will be displayed on screen
	* ⚠️ Notifications are sent by the service but displayed by the helper in-session UI application, `Exo.Overlay` (might rename this to `Exo.Helper` at some point)
* RGB Lighting
    * Flexible effect system allowing devices to expose their own specific effects with all supported settings
	* Hardware lighting effects are supported, as exposed by the drivers for the devices
	* Hardware persistence of lighting effects, if supported by the device
	* Software persistence of lighting effects, for all devices
    * Centralized lighting, allowing to apply an effect to all devices, with intelligent fallback.
* Lamps
    * Live status updates (if the light is changed externally)
    * On/Off
    * Brightness
    * Color Temperature
* Embedded monitors
	* Setting images to be displayed on devices equipped with controllable displays. (For example Stream Deck and Kraken Z)
	* Image library: Management of the list of images used by the service. All image need to be imported within the service before they are used. Animated images are of course supported.
	* Smart image transformation: When an image is assigned to an embedded monitor, it will be transformed in an appropriate format to be displayed in the device.
	* Caching of image transformations: Let's avoid doing the work multiple time. Once an image has been transformed, Exo will reuse the previous result.
	* Unique identification of images: Devices may find it useful to know if they have already seen an image previously. In some cases this will allow the image to be displayed way quicker.
	* Software persistence of image configuration, for all devices
* Device power management
	* Awareness of the battery level of devices that are able to report it
	* Awareness of the external power connection of (wireless) devices that support it
	* Low power mode setting for devices that support it
	* Idle timer setting for devices that support it
	* Low battery level notifications
	* Charging or discharging notifications, when applicable
* Monitor control
	* Brightness
	* Contrast
	* Audio Volume
	* Input Select (⚠️ Will be broken on many monitors **even when** they advertise the feature)
	* Various other settings, if supported by the monitor
	* A configuration system for overriding monitor details is available
	* ⚠️ Monitors tend to lie about the features they support, or even return invalid capabilities. The configuration system **must** be used to work around this. Please submit an issue or PR for support of specific monitors.
* Keyboard
	* Backlighting: The service will observe keyboard backlight changes and push overlay notifications
* Mouse
	* DPI change notifications
	* Configuration of DPI presets
	* Configuration of polling frequency when applicable
	* Manual DPI changes from the UI
	* DPI change overlay notifications
* GPU
	* Provide support for accessing connected monitors in non-interactive (service) mode. (May rely on fallback using the Windows API if necessary)
* Sensors
	* For devices that provide data readings, expose sensors that can be read periodically and displayed in the UI.
* Coolers
	* For cooling devices, or devices equipped with a fan, expose controllable coolers
	* Support for different cooling modes, depending on the hardware
		* Automatic cooling: Uses the internal cooling curves or algorithms of the device, as implemented in firmware or hardware.
		* Fixed cooling: Assigns a manual cooling power target to be used
		* Hardware cooling curve: Assigns a cooling curve to be used by the device FW/HW, based on internal sensors that the device supports.
		* Software cooling curve: Dynamically adjusts cooling power of the device based on any sensor accessible within Exo.

All text in the application can be localized, and in addition to the default English localization, the following languages are supported out of the box: French.

# Supported devices

NB: Support of a device does not mean that all of its features will be exposed in the application. It will be recognized and connected to the application, but the bricks may not yet be in place to expose the features.

* Logitech
	* All HID++ devices (with some possible exceptions), including through USB receivers: Battery level, keyboard reporting features, support for displaying dpi presets of mouse profiles, dpi change notifications.
	* Tested on:
		* Unifying Receiver 
		* Bolt Receiver
		* Lightspeed Receiver
		* G Pro X Superlight
		* MX Keys Mac
		* MX Keys Mac S
		* MX Keys Mac Mini
	* ⚠️ There is limited to no support for mouses in host mode. Reading onboard profiles is supported, but only dpi settings are used at the moment.
* Razer
	* DeathAdder V2 Pro (USB, Dongle, Bluetooth LE): Battery Level, Charge status, RGB lighting, DPI changes, DPI Presets, Low Power mode, Idle Sleep Timer
	* DeathAdder V3 Pro (USB, Dongle): Battery Level, Charge status, DPI changes, DPI Presets, Low Power mode, Idle Sleep Timer (NB: This device has not been tested, but shares most features of the V2, so it is expected to work fine)
	* Mouse Dock Chroma: RGB lighting
	* Mamba Chroma & Dock: DPI Level, RGB (This device is old and has many quirks, as it is hiding some important information from the host.)
	* DeathAdder 3.5G: Lighting, predefined DPI presets. (Using kernel driver; recommend using old kernel driver)
* Asus & Various RAM manufacturers:
	* Aura compatible RAM: RGB lighting (Provided that there is a SMBus driver for your motherboard or chipset, and that the RAM module ID is added to the list of supported module IDs is updated in the code)
		* G-Skill Trident Z Neo (F4-3600C18-32GTZN)
* NVIDIA
	* All GPUs: Support for the I2C interface to control connected monitors.
	* GeForce RTX 3090 FE and select other GPUs: RGB lighting
* Intel
	* WIP: Should at term be able to expose the I2C interface to control connected monitors, however the IGCL library support is currently very poor and doesn't work on many not-too-old configurations.
	* Monitor control via the I2C fallback (for when the IGCL library is unavailable, which is very frequent)
    * CPU: Temperature sensors.
* Microsoft
	* Surface Laptop Studio 1 and 2:
		* Fan sensors
		* Temperature sensors
		* Battery level and notifications
	* Others Surface Devices: Untested, therefore not enabled, but they can be
* Gigabyte
	* Z490 VISION D and other similar motherboards:
		* IT5702 RGB controller: RGB lighting
		* SMBus driver for providing access to RGB RAM and other devices. (⚠️ Only available when run in Administrator mode or as a service)
* LG
	* 27GP950 Monitor (USB): Standard Monitor control, RGB lighting.
	* 27GP950 Monitor (DP/HDMI): Standard Monitor control (if connected through supported GPU)
* Elgato
	* SteamDeck XL: Assigning images to buttons (⚠️ If you played with this and want to get rid of the images you assigned, you will have to manually delete the button configuration in `%ProgramFiles%\Exo\Exo.Service\cfg\dev\<RANDOM_DEVICE_ID>\scr`)
    * Ring Light, Key Light: On/Off, Brightness, Color Temperature
* Corsair
	* HX1200i: Sensors accessible via Corsair Link. (e.g. Temperature), Cooling control
* Eaton
	* Various UPS Models: Power consumption and battery level.
* NZXT
	* Kraken Z devices: Displaying custom images, Screen brightness, Cooling control, Sensors for Liquid temperature, Pump speed and Fan speed, RGB lighting accessories.
* Other
	* Generic monitor support (Requires a GPU driver for the GPU the monitor is connected to; May require the UI helper to be started if the GPU driver cannot directly provide I2C support)
	* Laptop integrated panel support (WMI Brightness)

# Planned Features

Features are being added bit by bit, and while some are not yet fully designed, there is actually a vision on what to be done:

* Programming system that will allow creating customized complex setups to fit any user need, with predictable state transitions.

# Running Exo

## Prerequisites

### Mandatory

Exo relies on these runtimes, that you can download from the official websites:

* .NET 9.0.5 runtime: https://dotnet.microsoft.com/en-us/download/dotnet/9.0
* Windows App SDK 1.7.2 Runtime: https://aka.ms/windowsappsdk/1.7/1.7.250513003/windowsappruntimeinstall-x64.exe
* PawnIO 2: https://pawnio.eu/

ℹ️ PawnIO is used for accessing low-level platform features in a safe way.
You will need it to get things like CPU temperature sensors working.

### Optional

Some devices come with kernel drivers that are made by the manufacturer and help with providing support for the device features.
When these drivers are installed on the system, the features exposed to the OS can be different.
In some cases, Exo will require drivers from the manufacturer, and in other cases it will not require them.

In any case, manufacturer drivers can't be bundled with Exo, for obvious reasons.

#### Razer kernel drivers

⚠️ Razer kernel drivers are not required anymore, and Exo should run fine **without** them. This section is kept for information only.

If you have installed and used Razer Synapse 3 with your device at one point, it is likely that those drivers are installed on your system.
You are free to decide whether to keep them or not. (Drivers can be uninstalled from the Windows device manager, using the driver view)

If you want to get the kernel drivers, (e.g. for preservation), the simplest way to get the drivers is to actually rely on a Synapse 3 installation:

1. Install or launch Razer Synapse 3 with your device(s) connected
2. Drivers will already be installed, but you can find the drivers in `C:\Program Files (x86)\Razer`.
3. Save the drivers somewhere else.
4. Either uninstall Razer Synapse (and reinstall the drivers if necessary) or disable and stop the Razer services (Setting them to manual startup is enough to disable them)

NB: It is also possible to obtain those drivers without a completing a full installation of Synapse 3, as there are multiple steps in the install.

### Razer DeathAdder 3.5G Kernel Drivers

Kernel drivers are strictly required to control this mouse, as its old design did not expose HID reports to the user.

Exo will work with either drivers provided by Synapse (*NOT* V3) or the legacy drivers. If you have Synapse installed, you should already be good to go.

If possible, advice is to rely on the legacy drivers, as the architecture of the newer drivers is way more complex and actually relies on **multiple** drivers cooperating together.
As such, the legacy drivers should generally consume less system resources. (Hopefully)

⚠️ You don't need the client application at all. I would even advise you to avoid installing it, as it could mess with some mouse settings in Windows.
You only need the actual driver part, which is possible to extract from the installer package. (the legacy driver is called `danew`. Either `danew32` or more likely `danew64`)

### ⚠️ Conflicts with other software

As is usually the case for this category of software, Exo can sometimes conflict with other software running to control a device.
This is not always the case and depends on the device, but it is advised to stop other software (apps and services) before running Exo, in order to avoid problems.

e.g.:
* Logitech software: For HID++ 2.0 devices, an application ID is used in the protocol to prevent problems. For HID++ 1.0 devices (e.g. USB receivers), some conflicts are possible, although the code tries to ignoring interferences.
* Razer Synapse (in case of a supported device): The Razer protocol is not really designed to avoid conflicts, so the softwares can run into problems if two are running simultaneously.
* Stream Deck: When accessing the device Exo can slightly disrupt the StreamDeck software, but this is probably an intentional behavior from Elgato in order to allow others to control the device. Distruption is instantly fixed by simply opening the main window of the Stream Deck software.
* RGB Fusion 2.0: As long as the software is not open and running any effects, it seems that there are generally no conflicts.
* NZXT CAM: If CAM is started prior to Exo, it will prevent it from accessing Kraken devices. If Exo is started prior to CAM, it will prevent CAM from accessing the device.

⚠️ Please also note that in recent versions of Windows, many devices will now strictly require administrator rights to be acessed. I believe this is part of an effort from Microsoft to make the system more secure by preventing random apps from accessing any device.
This will never be a problem if you run Exo as a service (which is the default configuration when using the installer), but it can be a problem if you try to run Exo manually or develop & debug within an IDE.

## Getting a binary release

Exo is now released through a prebuild MSI installer, which you just need to run to get everything running.

You can grab a binary release either from the [Releases page](https://github.com/hexawyz/Exo/releases) or a build artifact from a recent [GitHub actions build](https://github.com/hexawyz/Exo/actions).
Depending on the situation it might be better to grab a release directly from a recent build, as preview releases may contain some bugs that have been fixed afterwards. Refer to the commit list for more details.

⚠️ You may still need to manually install the Windows App SDK from Microsoft if you haven't already done so. This is required to run the UI, but the service will always properly start without it.

# Developing and building Exo

## Prerequisites

* Visual Studio 2026 (Version Supporting .NET 1.0 at least) with the following workloads:
	* ASP.NET development
	* C++ Desktop development (This is only needed for a tiny bit of code that is sadly unavoidable)
	* .NET Desktop development
	* UWP development

## Within Visual Studio

From within Visual Studio, there are different pre-defined launch configurations for combinations. If you want to test the service alone, you can start up `Exo.Service`.
Nowadays, it is however advised to start Visual Studio in administrator mode, as most devices will be inacessible otherwise. The service will still start, however, so it's up to you and your use-case.

## Generating a publish release

Releases are generated using the WiX project `Exo.InstallerPackage`. Building this project in release mode will produce an MSI installer releasing the current code.

The WiX project will automatically request a publish build of each of three main projects, and bundle them into the installer.

While it is still possible to build and publish the three main projects manually, it requires more work and is unlikely to provide much extra value.
As such, this approach is not recommended, unless you have a very specific need in mind.

# Architecture

Disclaimer: While I will always try to choose the most efficient design to provide the most generic features possible, design is a matter of opinion. As such, I cannot promise you that some parts of Exo won't feel over-engineered.

## Top Level View

Exo is written entirely in C# (with the exception of a small unavoidable C++ helper in DeviceTools), running on the latest version of .NET, which will provide great performance.

The product is currently split in three executables:

* `Exo.Service`:
  This executable is runnable as a Windows service or regular console application (useful for debugging).
  It centralizes the management of all devices and implements all the features.
* `Exo.Overlay`:
  A user-facing application that will display overlay notifications, and provide means of interacting with the service, such as starting the settings UI.
  It displays a custom menu that will in the future, run command that are programmed by the user (you!) within the service.
  ⚠️ This application also provides the monitor control proxy that will be used as a fallback for kernel GPU drivers that don't expose their I2C. This can only work when the application is started.
* `Exo.Settings.UI`:
  A modern WinUI 3 user interface that will communicate with the service and provide graphical view and controls over all the discovered and supported devices.

Splitting the application this way allows to further preserve system resources, as running a settings UI should not be necessary 100% of the time.

As a general principle, the service communicates with the user interfaces through named pipes, using a custom protocol that is light on resources.

## DeviceTools

`DeviceTools` is the hard and trusted backbone on which literally in `Exo` is built. Call it the framework, if you want.
It provides everything you will ever need to enumerate devices and communicate with them. Or if it doesn't, we will add it.

### DeviceQuery

The most commonly used piece of code across all of Exo, is certainly the [DeviceQuery](src/DeviceTools/DeviceTools.Core/DeviceQuery.cs).
With a single line of code, you can find one device in the system, with complex queries built trough strongly typed code.

For example:

````csharp
// Find devices matching Microsoft Surface Aggregator Module
var devices = await DeviceQuery.FindAllAsync
(
	DeviceObjectKind.Device,
	Properties.System.Devices.ClassGuid == DeviceClassGuids.System & Properties.System.Devices.BiosDeviceName == @"\_SB.WSID",
	cancellationToken
);

// Find all HID devices
var devices = await DeviceQuery.FindAllAsync
(
	DeviceObjectKind.DeviceInterface,
	Properties.System.Devices.InterfaceClassGuid == DeviceInterfaceClassGuids.Hid,
	cancellationToken
);
````

`DeviceQuery` exposes a few different access methods depending on your needs:

* `FindAllAsync`: Find all objects matching a given filter. (Returns all at once)
* `EnumerateAllAsync`: Enumerates all objects matching a filter. (Returns one at a time, as available)
* `WatchAllAsync`: Watches for all object arrival and removals, matching a filter. (Returns one change at a time, as available)
* `GetObjectPropertiesAsync`: Get properties of a single object, by Id.
* `GetObjectPropertyAsync`: Get a single property of a single object, by Id.
* `GetLocalizedObjectPropertyAsync`: Get a single property of a single object, localized if applicable, by Id. (Localization is object and property-dependent)

All known properties are mapped through [Properties](src/DeviceTools/DeviceTools.Core/Properties.cs).

The API of DeviceQuery is very similar to `Windows.Devices.Enumeration`, being based on what I believe to be the same core engine. The way it is surfaced, however, remains different, and Exo's `DeviceQuery` should prove more performant with a smaller footprint.
You can nonetheless find the documentation of most properties there: https://learn.microsoft.com/bg-bg/windows/win32/properties/props.
Some properties are not documented *or* do not expose a canonical name, but Exo can still map them.
In case some properties, documented or not, are missing, they can easily be added to the list in CSV format here: [properties](src/DeviceTools/DeviceTools.Core/properties.csv).
While undoubtedly far from exhaustive, the list currently cover all the needs, but improving it is always welcome.

### Device

A small helper, but indispensable nonetheless. Have you ever dreamt of being able to open a device? With `Device.CreateHandle`, this becomes possible!

Ok, just kidding. Opening a device is just the same as opening a file, you can use `SafeFileHandle` directly, for example through `File.OpenHandle`. Or… can you?!

As you will soon discover, those pesky built-in methods have a certain built-in limitation.
And, as you will also discover, some devices cannot be opened for anything. Which, is, well… annoying, right.

Except, what if I told you that, yes, you in fact can, open devices *for* nothing? Except, not with those pesky .NET builtins.
That's where `Device.CreateHandle` comes to rescue you. And I hope you appreciate the favor.

The last thing you need to discover is that, if you don't need to read or write to a device, you can just open it for nothing.
And when you can't open it for reading or writing anyway, it will just work. Yes, it is that dumb, but it is also great.
We surprisingly often _do_ _not_ _need_ to read or write to a device. Not in the file sense, at least.

NB: If you look at the code for `Device`, you will notice a few other methods, remnants from a past before `DeviceQuery`.
Do not use those methods. I am always a bit unsure about removing them as part of me believe they could still be of use, but, they are probably up for removal.

### DeviceStream

This is another workhorse of Exo. Almost all devices are accessed through kernel `HANDLE`s, regardless of how they are used later on.
`DeviceStream` is built on top of `FileStream` because all device `HANDLE` are file `HANDLE`s.

And what `DeviceStream` brings to the table is quite simple:

* `IoControl`
* `IoControlAsync`

Those two methods are the basic thing you need to work with drivers. And, most people seem to ignore it to this day, but calling drivers asynchronously is something very real that you definitely can do, just like any other file operation.
`DeviceTools` just does that for you. For almost free. Built on the nasty internals of `FileStream`, it exposes you a slick interface to connect to and communicate with any device.

Granted, is it really much of a stream anymore? Probably not. But `FileStream` remains the correct class to deal with file `HANDLE`, so here we are.

PROTIP: `DeviceStream` pairs **really** well with `Device.OpenHandle`. If anybody ask, you didn't hear this from me.

### HidDeviceStream

Built on top of `DeviceStream`, this supports everything you might want that `DeviceStream` could not provide you with. That is, if what you want is to communicate with HID devices.
Granted, we won't check that what you are trying to open is actually a HID device. Frankly, we couldn't care less. You can destroy the world is you want, the world is your computer, not mine.

Well, guess what… Remember our friend `IoControlAsync`?
Thanks to that, or maybe, because of that, `HidDeviceStream` brings you all the goodies:

* `GetManufacturerNameAsync`
* `GetProductNameAsync`
* `GetSerialNumberAsync`
* `GetStringAsync`
* `GetDeviceIdAsync`
* `GetCollectionDescriptorAsync`
* `SendFeatureReportAsync`
* `ReceiveFeatureReportAsync`
* `ReceiveInputReportAsync`

Your very expert eye may have noticed the lack of a `SentOutputReportAsync` method.
And guess, what, that absence is for a reason?

Remember what I said about not using device files as real files? I lied.
HID devices really *are* mapped as real files, or at least somewhat. You can just read HID input reports by reading from a file, and output feature reports by writing.
That is, of course, if you opened the device for the operation you need. That may probably come as a surprise to you, but, if you opened the device for nothing, you can do, well… not nothing, but… not… that.
The thing is, there is a very suble difference between asking for directly reading a report versus reading input reports buffered through the stream. It is quite of a boring topic, but just know to lookup that if you need.
And because for writing, there is no difference, there goes your `SentOutputReportAsync`. Just write to the damned stream like a normal person, okay.

All that is very nice an well, but what about those feature report functions?
Well first thing first, you didn't actually believe that because a just method has `Send` in its name and actually writes things to the device, it is a method to write something to a device?
And that just because a method has `Receive` in its name and actually actively asks the device for data that will be read, it is a read method?
Oh, how so naïve you are. Those are not I/O methods. Oh, well, they are, but they are not Read/Write methods.
Feature reports do not participate in standard file things. There is no buffering. It is very direct. Best we can do is offer you the `async`.
But because these are not strictly I/O, you can just use them however you want, even if your `HidDeviceStream` was, in fact, opened for nothing.

And what about all those other methods? Well, they are the same. Some may do something to the device (no, not _that_), but they just read some data for you.

And the best goodie of all? `GetCollectionDescriptorAsync`. This one gives you actuall HID collection data in a format that is actually meaningfully exploitable for the things you _will_ care about, unlike the terribly unhelpful things that the Window public APIs offers you.
But, don't be mistaken, this is _still_ data that has been parsed, processed by Windows. The HID descriptors _have been_ and **will be** split into those sometimes, as lovely as they may be, annoying HID collections.
But through `HidCollectionDescriptor`, what you get, is the most down-to-earth, exploitable information. Do you need the size of a specific report ID? We will just give it to you, nothing asked in return, like a mad man. .

So, do you now understand the infinite marvels of `HidDeviceStream`?

### HidFullDuplexStream

Remember when I daid that `HidDeviceStream` was everything you might want? Well, I lied, of course, again. But this is the last time, I promise.

It turns out that, a little undocumented and not well-known fact of `HANDLE`s on HID devices — either that, or I may have forgotten because it has been a long time — that those `HANDLE`s have a very annoying little behavior.
What could it be, you ask?

Well, if the name above did not give you a hint… In the rare, or maybe not-so-rare — who knows — event where you would want to actually read or write to an HID device, you may soon notice that doing so at the same time is literally impossible.
What?! Surely you are jokinkg? Are you probably thinking as you are reading that. Alas, I assure you, joking, I am not.
It may come as a suprise to most, and I assume the main reason for this being that `async` is mostly a C# thing, originally, but while you *can* read and write to a HID device through a `SafeFileHandle`, those two operations will happen one after another. That, and only that.
Surely, that cannot be such of a problem, may you think. But it is. See, many device protocols communicate through mostly asynchronous messages.
In order to catch asycnrhonous messages such as unpredictable notifications or responses to your requests, you might want to run a read loop like any decent, non-monstruous, human being would.
But wouldn't you soon stumble on a little problem? Well, see, your read loop is very nice, but it almost never receives any message. Even when you, as a very well-manered human being, took care to send messages to the device, eliciting a response from it.
Ah. Yes. To read, you need to write, but to write, you need to not read.
Well. That. Was is really annoying, right? Certainly as annoying as you are, reading all of this.

What a stroke of luck! I just happen to have a solution to offer you. And it is almost free.
Would you maybe know what is better than **one** `HidDeviceStream`? Why, of course, it is **two** `HidDeviceStream`!
For the price of just one `Stream`, get the power of two. Who told you that you could only open a device once?
Certainly not me. In fact, you could open your device a million times, for all I care. Windows, however, probably cares.
Anyway, yes, the solution is simply that dumb. You might think that it is stupid. You might think that it is weird.
It is not. And it works.
Just use it.

Of course, it may come times where you won't need the amazing powers of the great `HidDeviceStream`. Then, just don't use it. It, really, is that simple.
You have free will, please make good use of it. (Or at least, we like to pretend that you have free will, but nobody cares that much about you)

But well, what else does `HidDeviceStream` give you?
Not much, really. Instead of a single stream, you have actually 2 hidden within a bigger one, that is, 3 in total. And yes, I lied. Again. But that's it.

Reads will go though one stream, always the same one.
Writes will go through one stream, always the same one. The other one.

Is it dirty? Maybe. Who cares. It is still the same one device you loved since the start.
It'll work out, so don't worry.

### Honorable mentions

Because everyone is great, although some are greater than others, we can not leave without mentioning some of the other goodies that may be of use.

* Bluetooth LE APIs in: [BluetoothLeDevice](src/DeviceTools/DeviceTools.Bluetooth/BluetoothLeDevice.cs) (Somewhat of a rough shape, design could be improved, but goes straight to the point and is functional)
* Proper EFI Variable Access: [EfiEnvironment](src/DeviceTools/DeviceTools.Firmware/Uefi/EfiEnvironment.cs) (With extra power. Not as underwhelming as the more commonly known APIs)
* SMBIOS Parser: [SmBios](src/DeviceTools/DeviceTools.Firmware/SmBios.cs) (Unfinished, mapping tables is boring, but the most important ones are exposed)
* Access ACPI Tables: [Acpi](src/DeviceTools/DeviceTools.Firmware/Acpi.cs) through `GetTables()` (Very basic, no parsing offered. It just works)
* WinUSB APIs, **async*: [WinUsbDeviceExtensions](src/DeviceTools/DeviceTools.WinUsb/WinUsbDeviceExtensions.cs) (Yes, these are all static extension methods built on `DeviceStream`)
* Working with Linear11 format: [Linear11](src/DeviceTools/DeviceTools.Numerics/Linear11.cs) (This is unfinished. It works for what is needed.)
* RawInput: [DeviceTools.RawInput](src/DeviceTools/DeviceTools.RawInput/) (Not even sure that will ever be useful to any one. But one can only hope. Do note that RawInput remains unavoidable if you want to work with the keyboards and mouses for what they actually are. In user, GUI, mode.)

### Lower-level drivers

Those are basically libraries that you could use to work with compatible devices outside of Exo.
No device discovery service offered. Still buit on top of the other very robust `DeviceTools` APIs, but you're on your own.

* Logitech HID++ devices: [HidPlusPlusDevice](src/DeviceTools/DeviceTools.Logitech.HidPlusPlus/HidPlusPlusDevice.cs) (Pure HID, but will require Administrator on most recent versions of Windows)
* Microsoft Surface devices: [SurfaceSerialHubTransport](src/DeviceTools/DeviceTools.SurfaceSerialHub/SurfaceSerialHubTransport.cs) (Still based on the official drivers, will require Administrator, of course)

## Core

At its core, Exo is written with, and on top of helper libraries named `DeviceTools`, which provide access to useful and necessary device APIs.

The service itself is split in different layers:

* Driver layer: In order to expose features, a driver needs to be implemented for each device (or group of devices), which will expose a mostly direct mapping of hardware features of the device.
* High level service layer: For each group of features (e.g. RGB lighting), a service will collect the matching devices and expose the features in a centralized way.
* Communication layer: UI-oriented features are all mapped through a custom protocol. (Actually two as there are two clients)
* Core services: Everything that doesn't fit in the above categories
	* Configuration service that will persist important configuration
	* Device registry that references all known devices, connected or not
	* Discovery orchestrator that will detect and load optional components and drivers from plugin assemblies

In general, although Exo is opinionated towards managing hardware devices, it is designed more as a general-purpose management system that could be used outside of the scope of a computer.

## Device discovery

Before even speaking of drivers, it is important to understand that devices can be discovered in multiple ways.
We will generally on the Windows device APIs to enumerate devices and receive notifications, but there is some relatively heavy-lifting to do in order to consolidate the information in a useful way.
This is where the discovery orchestrator and the various discovery subsystems step in…

### The discovery orchestrator

The discovery orchestrator is responsible for orchestrating all the discovery and instanciation of the non-mandatory services within Exo, such as discovery subsystems and drivers.

It will scan plugin assemblies to identify all discovery subsystems and all component or driver factories, then wire everything together as needed, making sure to only load the required assemblies in memory.

This key part of the software is quite complex and may look a bit over-engineered-looking, but it provides the critical features necessary to manage components and drivers without loading everything in memory and duplicating a lot of code.

### Mandatory and optional components

Exo is built in a way so that many components are optional loaded **on-demand**. These components are defined within assemblies in the `plugins` directory and loaded on-demand.
There is only one component that is strictly mandatory, and that is, as such, not placed in the `plugins` directory. This special component is the root discovery subsystem.

Among assemblies placed in the `plugins` directory, some may declare mandatory components by tying them to the root discovery subsystem.
Components created in that way will never be unloaded. This is typically the case of all discovery subsystems.

These components are optional in the sense that you *can* remove them from the service. But if the assemblies are present, they will be loaded automatically when deemed necessary.

### Discovery subsystems

The discovery subsystems will listen for components using means appropriate for the kind of component they manage.

Specifically in the case of devices, they will watch for already connected devices, and device arrivals and removals.
They will then provide a consolidated view of the device information to the driver factories, so that these can focus only on the features specific to the device they are supporting.

Each discovery subsystem uses a set of attributes to match drivers with discovered devices, generally allowing a factory to match multiple devices.
Each discovery subsystem also provides a specific set of parameters to be used directly in factory methods, through a Creation Context.
Factories are discovered by the discovery orchestrator when a new assembly is detected (generally on first launch or after an update). The orchestrator will also take care of invoking the factory method by binding the parameters appropriately.

The list of all currently available discovery subsystems as well as the attributes they use to match devices to drivers, can be found below:

* Root in `Exo.Discovery.Root`, which is in charge of pulling in all the mandatory components.
	* Available factory parameters: [RootComponentCreationContext](src/Exo/Discovery/Exo.Discovery.Root/RootComponentCreationContext.cs)
	* Factory unique keys: [RootComponent](src/Exo/Discovery/Exo.Discovery.Root/RootComponentAttribute.cs)
* HID in `Exo.Discovery.Hid`, which is in charge of instantiating drivers for HID devices.
	* Available factory parameters: [HidDriverCreationContext](src/Exo/Discovery/Exo.Discovery.Hid/HidDriverCreationContext.cs)
	* Device matching keys by priority:
		1. [ProductVersion](src/Exo/Core/Exo.Core/ProductVersionAttribute.cs)
		2. [ProductId](src/Exo/Core/Exo.Core/ProductIdAttribute.cs)
		3. [VendorId](src/Exo/Core/Exo.Core/VendorIdAttribute.cs)
* PCI in `Exo.Discovery.Pci`, which is in charge of instantiating drivers for PCI devices. (NB: currently only supports GPUs)
	* Available factory parameters: [PciDriverCreationContext](src/Exo/Discovery/Exo.Discovery.Pci/PciDriverCreationContext.cs)
	* Device matching keys by priority:
		1. [ProductVersion](src/Exo/Core/Exo.Core/ProductVersionAttribute.cs)
		2. [ProductId](src/Exo/Core/Exo.Core/ProductIdAttribute.cs)
		3. [VendorId](src/Exo/Core/Exo.Core/VendorIdAttribute.cs)
* SMBIOS in `Exo.Discovery.SmBios`, which is in charge of instantiating drivers for devices detected through the SMBIOS tables:
	* `SystemManagementBiosRamDiscoverySubsystem`: RAM Modules (Identified by Manufacturer and Part #)
		* Available factory parameters: [RamModuleDriverCreationContext](src/Exo/Discovery/Exo.Discovery.SmBios/RamModuleDriverCreationContext.cs)
		* Device matching keys: [RamModuleId](src/Exo/Core/Exo.Core/RamModuleIdAttribute.cs)
	* `SystemManagementBiosMotherboardDiscoverySubsystem`: Motherboards (Identified by Manufacturer and Product, should generally be enough to flag actual motherboards)
		* Available factory parameters: [MotherboardDriverCreationContext](src/Exo/Discovery/Exo.Discovery.SmBios/MotherboardDriverCreationContext.cs)
		* Device matching keys by priority:
			1. [ProductName](src/Exo/Core/Exo.Core/ProductNameAttribute.cs)
			2. [ManufacturerName](src/Exo/Core/Exo.Core/ManufacturerNameAttribute.cs)
* Monitor in `Exo.Discovery.Monitor`, which is in charge of instantiating drivers for monitor devices.
	* Available factory parameters: [MonitorDriverCreationContext](src/Exo/Discovery/Exo.Discovery.Monitor/MonitorDriverCreationContext.cs)
	* Device matching keys by priority:
		1. [MonitorId](src/Exo/Core/Exo.Core/MonitorIdAttribute.cs)
		2. [PnpVendorId](src/Exo/Core/Exo.Core/PnpVendorIdAttribute.cs)
		3. [DeviceInterfaceClass](src/Exo/Core/Exo.Core/DeviceInterfaceClassAttribute.cs)<[DeviceInterfaceClass](src/Exo/Core/Exo.Core/DeviceInterfaceClass.cs).Monitor> (Fallback driver)
* DNS-SD in `Exo.Discovery.DnsSd`, which is in charge of instantiating drivers for IP devices (services) discovered through DNS Service Discovery (also called mDNS or Bonjour).
	* Available factory parameters: [DnsSdDriverCreationContext](src/Exo/Discovery/Exo.Discovery.DnsSd/DnsSdDriverCreationContext.cs)
	* Device matching keys: [DnsSdServiceType](src/Exo/Discovery/Exo.Discovery.DnsSd/DnsSdServiceTypeAttribute.cs)

NB: Except for the root discovery subsystem, which is used to pull all the other ones, all discovery subsystems are themselves implemented as discoverable components.
This means that adding a discovery subsystem into the mix is very easy.

## Drivers

A driver for a device will derive from the `Driver` class, and implement `IDeviceDriver<>` for various kinds of features, such as `ILightingDeviceFeature`.

The drivers are instantiated from one or more factories declared as static methods attaching themselves to one or more discovery subsystems using the `DiscoverySubsystem<>` attribute.

The set of parameters available to the factory method depends on the device discovery subsystem. Their driver creation context will expose all of the available properties, and the factories will automatically be matched and validated by the discovery orchestrator.

In addition to this, discovery subsystems will use custom attributes to match devices to an appropriate factory method.
While those attributes are subsystem-dependent, the principle should be relatively easy to understand using a code example of a factory method declaration for a HID device:

````csharp
// This factory is attached to the HID discovery subsystem
[DiscoverySubsystem<HidDiscoverySubsystem>]
[DeviceInterfaceClass(DeviceInterfaceClass.Hid)]
// This factory handles devices matching USB VID 048D & PID 5702
[ProductId(VendorIdSource.Usb, 0x048D, 0x5702)]
public static async ValueTask<DriverCreationResult<SystemDevicePath>?> CreateAsync
(
	ImmutableArray<SystemDevicePath> keys,
	ushort productId,
	ushort version,
	ImmutableArray<DeviceObjectInformation> deviceInterfaces,
	ImmutableArray<DeviceObjectInformation> devices,
	string topLevelDeviceName,
	CancellationToken cancellationToken
)
````

You can take a look at any of the drivers to get more specific examples of how things are done.

⚠️ What we call Driver in Exo is analogous to what a Driver is in kernel terms, except that Exo is run from user mode.
A driver in exo **can** rely on a kernel driver (generally provided by the manufacturer), but the goal is to avoid this as much as possible, when it is reasonable to do so.
Obviously, GPU support will always go through official drivers and manufacturer APIs.

Example of drivers:
	* Basic driver example in form of the Generic Monitor driver: [GenericMonitorDriver](src/Exo/Devices/Exo.Devices.Monitors/GenericMonitorDriver.cs)
	* Supporting a relatively old HID mouse through different (official) kernel drivers: [RazerDeathAdder35GDeviceDriver](src/Exo/Devices/Exo.Devices.Razer.Legacy/RazerDeathAdder35GDeviceDriver.cs)
	* Relying on an official kernel driver, Surface system driver: [SurfaceSerialHubDriver](src/Exo/Devices/Exo.Devices.Microsoft.Surface/SurfaceSerialHubDriver.cs)
	* Complex, feature-packed, HID and WinUSB based driver (reuires official INF), NZXT Kraken driver: [KrakenDriver](src/Exo/Devices/Exo.Devices.Nzxt.Kraken/KrakenDriver.cs)
	* Basic USB HID driver, Gigabyte Fusion 2.0 LED driver: [RgbFusionIT5702Driver](src/Exo/Devices/Exo.Devices.Gigabyte/RgbFusionIT5702Driver.cs)
	* DNS-SD based driver, Elgato Light driver: [ElgatoLightDriver](src/Exo/Devices/Exo.Devices.Elgato.Lights/ElgatoLightDriver.cs)

### Supported feature categories

Each driver must implement one or more features of one or more features category, through which the device features will be exposed.

#### `IGenericDeviceFeature`: Generic features

Features that are not specific to any device types will be in this category.

#### `IKeyboardDeviceFeature`: Keyboard features

Most keyboards would expose one or more features of this category.

#### `IMouseDeviceFeature`: Mouse features

Most mouses would expose one or more features of this category.

#### `IMonitorDeviceFeature`: Monitor features

Features in this category are used to expose features specific to monitor devices.

#### `IDisplayAdapterDeviceFeature`: Display adapter features

Currently only provides `IDisplayAdapterI2CBusProviderFeature`, which is used for a display adapter to give access to DDC/CI monitors.

#### `ILightingDeviceFeature`: Lighting features

Drivers for devices providing lighting zones would implement features in this category, starting with `ILightingControllerFeature`.

#### `IEmbeddedMonitorDeviceFeature`: Embedded monitor features

Drivers for devices providing embedded displays would implement features in this category, especially `IEmbeddedMonitorControllerFeature`.

#### `IMotherboardDeviceFeature`: Motherboard features

Currently only provides `IMotherboardSystemManagementBusFeature`, which is used to provide access to the SMBus device on the motherboard.

This feature will be used to access RGB RAM that is controlled through SMBus.

#### `ISensorDeviceFeature`: Sensors features

Drivers for devices exposing sensors would generally implement features in this category, starting with `ISensorsFeature`.

Most drivers would also provide `ISensorsGroupedQueryFeature` as a means to efficiently query multiple sensors at once, depending on the usefulness.

#### `ICoolingDeviceFeature`: Cooling features

All devices having a controllable cooler would usually expose it through the `ICoolingControllerFeature` interface.

# Adding a monitor configuration

Support for various monitors can be improved or greatly improved by providing a custom configuration for your monitor.

Custom monitor configurations are located in [src/Exo/Devices/Exo.Devices.Monitors/Definitions](src/Exo/Devices/Exo.Devices.Monitors/Definitions/) in JSON format.
Those configurations will be parsed transformed into binary format during the build, in order to provide efficient runtime lookup.

## Determine if a custom configuration is needed

In all cases, you will need some degree of understanding of the VESA MCCS 2.2 specification. If you understand what is the capabilities string and what are VCP codes, you're probably good to go.

You may need a custom monitor configuration if:

* You want to provide a custom friendly name for the model of your monitor
* Your monitor incorrectly exposes VCP features, or if some of the exposed features are buggy (e.g. do not do what is expected)
* Some of the features that your monitor actually provides are not advertised in the capabilities string
* Features of your monitor have an unusual, non-standard mapping. (i.e. the VCP codes do not match the MCCS spec)
* Your monitor supports some of the custom features provided by Exo, and you want to enable them for your monitor:
	* Input lag
	* Response time
	* Blue light filter
	* On/Off power indicator
* You need to customize the text for discrete values of a setting such as input select

## Format of a custom configuration

The custom configuration model is defined in [src/Exo/Core/Exo.Core/Monitors/MonitorDefinition.cs](src/Exo/Core/Exo.Core/Monitors/MonitorDefinition.cs).

````json
{
	// Friendly name that will be used for the device
	"name": "BRAND Monitor",
	// Can override the capabilities string if desired. May be especially useful for monitors with a bogus capabilities string.
	"capabilities": null,
	// Provide manual overrides of some monitor features
	"overriddenFeatures": [
		// Provide a configuration to define the power indicator feature of the monitor
        {
            "vcpCode": 43,
            "feature": "powerIndicator",
			// Provide some explicit discrete values for the setting (if the setting is a discrete setting)
            "discreteValues": [
                {
                    // Off
                    "value": 1,
                    "nameStringId": "a9f9a2e6-2091-4bd9-b135-a4a5d6d4009e"
                },
                {
                    // On
                    "value": 2,
                    "nameStringId": "4d2b3404-1cb1-4536-918c-80facc124cf9"
                }
            ]
        },
		// Provides a configuration for the "Video Black Level (Red)" feature of the monitor, with a custom maximum value
        {
            "vcpCode": 108,
            "feature": "videoBlackLevelRed",
			// This maximum value will override the maximum returned by the monitor GetVCPFeature call.
            "maximumValue": 255
        },
	],
	// Ignore specific VCP codes from the capabilities string.
	"ignoredCapabilitiesVcpCodes": [
		// Ignore the Input Select VCP code
		96
	],
	// Allow to ignore all features advertised by the capabilities string and only rely on overriddenFeatures.
	// This is a stronger and simpler version of ignoredCapabilitiesVcpCodes.
	"ignoreAllCapabilitiesVcpCodes" : false
}
````

The strings are mapped using the metadata system of Exo.

## Naming your custom configuration

Custom configurations are named by the monitor (PNP) device ID, which is composed of 3 letters indicating the vendor, and 4 hexadecimal digits indicating the product ID.

A configuration can be mapped to multiple monitor IDs by separating those IDs with dashes.
For example, a configuration for monitor with the IDs `GSM5BBF`, `GSM5BC0` and `GSM5BEE`, should be named `GSM5BBF-GSM5BC0-GSM5BEE.json`.

# The metadata system

Exo provides a metadata system to provide non-critical data for devices that will mainly be used within the UI.

The core metadata component is the `Strings` component. (Example: [Strings](src/Exo/Devices/Exo.Devices.Nzxt/Strings.json), [Strings](src/Exo/Devices/Exo.Devices.Nzxt.Kraken/Strings.json))
This component will provide localizable strings everywhere across the application. Those strings will always be referenced through a unique ID in the form of a GUID.

Other metadata components are:

* `LightingEffects`: Provides metadata for lighting effects. Example: [LightingEffects](src/Exo/Devices/Exo.Devices.Nzxt/LightingEffects.json)
* `LightingZones`: Provides metadata for lighting zones. Example: [LightingZones](src/Exo/Devices/Exo.Devices.Nzxt/LightingZones.json)
* `Sensors`: Provides metadata for sensors. Example: [Sensors](src/Exo/Devices/Exo.Devices.Nzxt.Kraken/Sensors.json)
* `Coolers`: Provides metadata for coolers. Example: [Coolers](src/Exo/Devices/Exo.Devices.Nzxt.Kraken/Coolers.json)

## GUID as object identifiers

Most elements within Exo are identified with a GUID. This GUID will be used to reference the element from various places, and will be used as (part of) the metadata key for the object.

Strings are no exception, and all (localizable) strings are referenced using their unique GUID.

## Defining metadata

As part of plugins, providing metadata is as simple as adding a JSON file appropriately named with the metadata category, e.g. `Strings.json`.
Metadata added in this way will be automatically detected, built and published with Exo.

NB: The service provides does provide core `Strings` and `LightingEffects` metadata, but those are not discovered dynamically.
It might make sense to provide common strings as part of the `Strings.json` file of `Exo.Service`.

The format of metadata depends on the kind of metadata represented. You can find examples in the code, or locate the core definitions in [Exo.Metadata](Exo.Metadata).

## When to provide metadata

You generally need to provide metadata as soon as you introduce a new UI-facing element that is identified by a GUID. (Lighting effect, lighting zone, sensor, cooler, …)

All those UI-facing elements will at least need to be provided with a friendly name that can be localized, and the way to provide that is through metadata.

## Example of string metadata

````json
{
	// Freshly generated GUID for a new string. (e.g. by calling Guid.NewGuid)
	"3d82a39b-9fd7-4393-854e-3c0e69532425": {
		// NB: English is considered to be the default. Always provide an english version for a string.
		"en": "The english text",
		"fr": "The french text",
		"de": "The german text",
		"ja": "The japanese text",
	}
}
````

# PowerShell functions to quickly generate or format GUIDs

As you may need to generate quite a few GUIDs when adding new features, these PowerShell functions may prove to be very useful:

````PowerShell
function New-Guid {
    param (
        [int] $Count = 1
    )

    for ($local:i = 0; $i -lt $Count; $i++) {
        Write-Output ([System.Guid]::NewGuid());
    }
}

function Format-Guid {
    param (
        [Parameter(Mandatory, ValueFromPipeline)]
        [System.Guid[]] $Guid
    )

    process {
        $local:Bytes = $Guid.ToByteArray();
        Write-Output "new Guid(0x$([System.BitConverter]::ToUInt32($local:Bytes, 0).ToString("X8")), 0x$([System.BitConverter]::ToUInt16($local:Bytes, 4).ToString("X4")), 0x$([System.BitConverter]::ToUInt16($local:Bytes, 6).ToString("X4")), 0x$($local:Bytes[8].ToString("X2")), 0x$($local:Bytes[9].ToString("X2")), 0x$($local:Bytes[10].ToString("X2")), 0x$($local:Bytes[11].ToString("X2")), 0x$($local:Bytes[12].ToString("X2")), 0x$($local:Bytes[13].ToString("X2")), 0x$($local:Bytes[14].ToString("X2")), 0x$($local:Bytes[15].ToString("X2")))"
    }
}
````
