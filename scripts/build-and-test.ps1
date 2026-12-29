# Common cleanup
dotnet clean "../RolandK.GpxViewer2.core.slnf"

# Build and test
dotnet build -c Debug "../RolandK.GpxViewer2.core.slnf"
dotnet test -c Debug "../RolandK.GpxViewer2.core.slnf"