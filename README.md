## Assignment - 3 GAM531

1. This assignment was implemented using the OpenTK library, which provides a C# wrapper for OpenGL functionality. OpenTK was chosen because it provides comprehensive access to modern OpenGL features while maintaining a clean, object-oriented API that integrates well with .NET 8.

1. The cube was rendered using a Vertex Buffer Object (VBO) with 8 vertices and an Element Buffer Object (EBO) with 36 indices to create the 12 triangles. The implementation features interactive rotation control using arrow keys - left/right keys rotate the cube around the Y-axis while up/down keys rotate it around the X-axis. The rendering uses the model-view-projection matrix pipeline, with the camera positioned 3 units away from the origin for optimal viewing.

### Example screenshot

![Cube Demo](cube_demo.png)

The screenshot shows the rendered cube with an orange color applied through the fragment shader. The cube is displayed with proper perspective and rotation.
