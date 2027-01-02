# Issue
The UI test project finished with errors because of an invalid Avalonia license. The License was there but 
we don't need any advanced features here. Restructure the project in the way, that only the desctop application itself
is using advanced Avalonia tooling. The test project should not include them any more.