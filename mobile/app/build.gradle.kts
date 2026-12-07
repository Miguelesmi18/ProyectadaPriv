plugins {
    alias(libs.plugins.android.application)
}

android {
    namespace = "com.example.proyectadamobileapp"
    compileSdk {
        version = release(37) {
            minorApiLevel = 1
        }
    }

    defaultConfig {
        applicationId = "com.example.proyectadamobileapp"
        minSdk = 30
        // 36 y no 37: con targetSdk 37, Android 17 bloquea las conexiones a la red local
        // (como 10.0.2.2, la API desde el emulador) si no se pide el permiso ACCESS_LOCAL_NETWORK
        targetSdk = 36
        versionCode = 1
        versionName = "1.0"

        testInstrumentationRunner = "androidx.test.runner.AndroidJUnitRunner"
    }

    buildTypes {
        release {
            optimization {
                enable = false
            }
        }
    }
    compileOptions {
        sourceCompatibility = JavaVersion.VERSION_11
        targetCompatibility = JavaVersion.VERSION_11
    }
}

dependencies {
    implementation(libs.androidx.activity.ktx)
    implementation(libs.androidx.appcompat)
    implementation(libs.androidx.core.ktx)
    implementation(libs.androidx.recyclerview)

    // Acceso a la API (REGLA-0489-067): Gson, Retrofit y su conversor de Gson, en la última versión
    implementation(libs.gson)
    implementation(libs.retrofit)
    implementation(libs.retrofit.converter.gson)
    testImplementation(libs.junit)
    androidTestImplementation(libs.androidx.espresso.core)
    androidTestImplementation(libs.androidx.junit)
}
