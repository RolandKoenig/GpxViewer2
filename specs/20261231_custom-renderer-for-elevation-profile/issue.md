# Issue
We are using LiveCharts2 for rendering the elevation profile. Problem: It is build against older Avalonia and Skia versions.
To fix that, we should:
 - Drop usage of LiveCharts2 
 - Build our own elevation profile renderer using the rendering APIs of Avalonia

What we need from the view:
 - It should show the elevation profile in an XY diagram
 - X-Axis is the distance in km
 - Y-Axis is the elevation in meters
 - Scrool and zoom is not needed, please map data to the available space
 - Y-Axis should start at 0 (fixed) and go up to 3000 meters or more if needed
 - X-Axis should start at 0 (fixed) and go up to the maximum distance of the profile
 - X-Axis should be labeled with km
 - Y-Axis should be labeled with meters