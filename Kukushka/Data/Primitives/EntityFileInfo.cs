using System;

namespace Kukushka.Data.Primitives;

public record EntityFileInfo(string FileName, long Length, DateTime UploadDate);