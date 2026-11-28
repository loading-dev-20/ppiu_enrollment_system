namespace PPIU_Enrollment_System;

internal interface ILoadablePage
{
    Task EnsureLoadedAsync();
}
