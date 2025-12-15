# simple_raytracing_in_unity
## RU
Простой шейдер рейтрессинга написаныный на Unity 6.2, созданный для обучающих целей. В данном проекте работает движение и поворот камеры, а также задача количества отражений.

Проект был написан по туториалу:
https://www.youtube.com/watch?v=lHkJXVYQC7g

### Настройка
Присоедините `MyCameraMovement` и `MyRaytracer` к Main Camera. После этого нужно будет прикрепить остальные файлы и объекты как указано на скриншоте ниже:

<img width="760" height="356" alt="изображение" src="https://github.com/user-attachments/assets/0a07b0da-5380-417a-9f9f-4cbc3bb0bdb2" />

Создайте Input Action через:
```Assets -> Create -> Input Action```
Откройте этот объект и настройте, к примеру, как указано на скришноте:

<img width="742" height="292" alt="изображение" src="https://github.com/user-attachments/assets/15426bb9-847c-4a75-8002-394e27baa8a7" />

Перетащите `MyComputeShader` из папки ассетов и прикрепите к `MyRaytracer` скрипту через окно Main Camera. Directional Light возьмите из иерархии (Hierarchy) сцены.

Также нужно будет где-то достать текстуры скайбокса. Например отсюда их можно будет скачать: https://assetstore.unity.com/packages/2d/textures-materials/sky/allsky-free-10-sky-skybox-set-146014
Перед прикреплением скайбокса, не забудьте изменить Shape у скайбокса на 2D:

<img width="1516" height="993" alt="изображение" src="https://github.com/user-attachments/assets/a48f203e-eb37-4330-a2fa-fed88d75f1c9" />

Готово.

## EN
A simple raytracing shader built in Unity 6.2, designed for educational purposes. Features include camera movement and adjustable reflection depth.

This project was created based on the following YouTube tutorial:
https://www.youtube.com/watch?v=lHkJXVYQC7g

### How to Set Up

Attach the `MyCameraMovement` and `MyRaytracer` scripts to the Main Camera. Then, assign the corresponding assets (as shown in the screenshot below) to the script fields.

<img width="760" height="356" alt="изображение" src="https://github.com/user-attachments/assets/0a07b0da-5380-417a-9f9f-4cbc3bb0bdb2" />

Create a new Input Action asset via:
```Assets → Create → Input Action```
Open the file and configure the actions as shown below:

<img width="742" height="292" alt="изображение" src="https://github.com/user-attachments/assets/15426bb9-847c-4a75-8002-394e27baa8a7" />

Drag the `MyComputeShader` from the Assets folder and assign it to the `MyRaytracer` script. Use the existing Directional Light from the Scene Hierarchy.

Also you need a skybox
You need to download a skybox texture from somewhere. For example you can download here: https://assetstore.unity.com/packages/2d/textures-materials/sky/allsky-free-10-sky-skybox-set-146014
Before assigning it to the camera, change the Skybox Shape from Cube to 2D in the Render Settings.

<img width="1516" height="993" alt="изображение" src="https://github.com/user-attachments/assets/a48f203e-eb37-4330-a2fa-fed88d75f1c9" />

That's all.
