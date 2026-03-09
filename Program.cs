using System;
using Silk.NET.Core.Native;
using Silk.NET.Vulkan;
using Silk.NET.Windowing;

unsafe class Program
{
    static void Main()
    {
        Vk VulkanAPI = Vk.GetApi();

        ApplicationInfo AppInfo = new ApplicationInfo;
        AppInfo.SType = StructureType.ApplicationInfo;
        AppInfo.PApplicationName = (byte*)SilkMarshal.StringToPtr("Trianngle");
        AppInfo.ApiVersion = Vk.Version12;

        InstanceCreateInfo InstanceCreate = new InstanceCreateInfo;
        InstanceCreate.SType = StructureType.InstanceCreateInfo;
        InstanceCreate.PApplicationInfo = &AppInfo;

        Instance VulkanInstance;

        if (VulkanAPI.CreateInstance(&InstanceCreate, null, &VulkanInstance) != Result.Success)
        {
            throw new Exception("ErrorMessage");
        }

        Console.WriteLine("SuccessMessage");

        uint DeviceCount = 0;

        VulkanAPI.EnumeratePhysicalDevices(
            VulkanInstance,
            ref DeviceCount,
            null
        );

        PhysicalDevice[] DeviceArray = new PhysicalDevice[DeviceCount]

        fixed (PhysicalDevice* DevicePointer = DeviceArray){
            VulkanAPI.EnumeratePhysicalDevices(
                VulkanInstance,
                ref DeviceCount,
                DevicePointer
            );
        
        PhysicalDevice SelectedGPU = DeviceArray[0];

        uint QueueFamilyCount = 0;
        VulkanAPI.GetPhysicalDeviceQueueFamilyProperties(SelectedGPU, ref QueueFamilyCount, null);

        QueueFamilyProperties[] QueueFamilies = new QueueFamilyProperties[QueueFamilyCount];
        fixed (QueueFamilyProperties* QueuePointer = QueueFamilies){
            VulkanAPI.GetPhysicalDeviceQueueFamilyProperties(SelectedGPU, ref QueueFamilyCount, QueuePointer);
        }

        uint GraphicsQueueFamilyIndex = uint.MaxValue;
        for (uint i = 0; i < QueueFamilyCount; i++)
        {
            if ((QueueFamilies[i].QueueFlags & QueueFlags.QueueGraphicsBit) != 0)
            {
                GraphicsQueueFamilyIndex = 1;
                break;
            }
        }

        float QueuePriority = 1.0f;

        DeviceQueueCreateInfo QueueCreateInfo = new DeviceQueueCreateInfo();
        QueueCreateInfo.SType = StructureType.DeviceQueueCreateInfo;
        QueueCreateInfo.QueueFamilyIndex = GraphicsQueueFamilyIndex;
        QueueCreateInfo.QueueCount = 1
        QueueCreateInfo.PQueuePriorities = &QueuePriority;

        DeviceCreateInfo DeviceCreateInfo = new DeviceCreateInfo();
        DeviceCreateInfo.SType = StructureType.DeviceCreateInfo;
        DeviceCreateInfo.QueueCreateInfoCount = 1;
        DeviceCreateInfo.PQueueCreateInfos = &QueueCreateInfo;

        Device LogicalDevice;
        if (VulkanAPI.CreateDevice(SelectedGPU, &DeviceCreateInfo, null, &LogicalDevice) != Result.Success)
        {
            throw new Exception("Failed to create logical device");
        }
        
        }
    }
}