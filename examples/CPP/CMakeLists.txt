cmake_minimum_required(VERSION 3.20)

set(CMAKE_CXX_STANDARD 20)
set(CMAKE_CXX_STANDARD_REQUIRED ON)

project(ERS_Template VERSION 0.1)

# Configure ERS version - change this when a new version is available
set(ERS_VERSION "0.9.0")

# URLs for ERS binaries
set(ZIP_URL "https://github.com/Incontrolsim-dev/ERS_Binaries/releases/download/${ERS_VERSION}/ERS_CPP.zip")
set(ZIP_FILE "${CMAKE_BINARY_DIR}/ERS_CPP.zip")
set(EXTRACT_DIR "${CMAKE_BINARY_DIR}/ers_cpp")
set(VERSION_FILE "${CMAKE_BINARY_DIR}/ers_cpp/ERS_VERSION.txt")

# Check if we need to download
set(DO_DOWNLOAD OFF)
if(NOT EXISTS "${ZIP_FILE}")
    set(DO_DOWNLOAD ON)
    message(STATUS "ERS_CPP.zip not found, will download version ${ERS_VERSION}")
elseif(NOT EXISTS "${VERSION_FILE}")
    set(DO_DOWNLOAD ON)
    message(STATUS "Version file not found, will re-download version ${ERS_VERSION}")
else()
    # Read stored version
    file(READ "${VERSION_FILE}" STORED_VERSION)
    string(STRIP "${STORED_VERSION}" STORED_VERSION)

    if(NOT "${STORED_VERSION}" STREQUAL "${ERS_VERSION}")
        set(DO_DOWNLOAD ON)
        message(STATUS "Version changed: ${STORED_VERSION} -> ${ERS_VERSION}, will re-download")
    else()
        message(STATUS "ERS_CPP version ${ERS_VERSION} is already downloaded and up to date")
    endif()
endif()

if(DO_DOWNLOAD)
    # Download
    file(DOWNLOAD
        "${ZIP_URL}"
        "${ZIP_FILE}"
        SHOW_PROGRESS
        TIMEOUT 300
        STATUS DOWNLOAD_STATUS
    )

    # Check download status
    list(GET DOWNLOAD_STATUS 0 STATUS_CODE)
    list(GET DOWNLOAD_STATUS 1 ERROR_MSG)

    if(NOT STATUS_CODE EQUAL 0)
        message(FATAL_ERROR "Failed to download ERS_CPP: ${ERROR_MSG}")
    endif()

    message(STATUS "Downloaded ERS_CPP version ${ERS_VERSION} successfully")

    # Extract
    file(ARCHIVE_EXTRACT
        INPUT "${ZIP_FILE}"
        DESTINATION "${EXTRACT_DIR}"
    )

    # Store version for future checks
    file(WRITE "${VERSION_FILE}" "${ERS_VERSION}")
    message(STATUS "Stored version ${ERS_VERSION} in ${VERSION_FILE}")
endif()

# Add command line arguments for specific compilers
if(CMAKE_CXX_COMPILER_ID STREQUAL "GNU")
    add_compile_options(-fPIC)
elseif(CMAKE_CXX_COMPILER_ID STREQUAL "Clang")
    add_compile_options(-fPIC)
elseif(CMAKE_CXX_COMPILER_ID STREQUAL "MSVC")
endif()

# Create ERS target
file(GLOB_RECURSE ERS_SDK_SOURCES
    "${EXTRACT_DIR}/SDK/Include/*.cpp"
    "${EXTRACT_DIR}/SDK/Include_Minimal/*.cpp"
)
add_library(ers STATIC ${ERS_SDK_SOURCES})
set_property(TARGET ers PROPERTY CXX_STANDARD 20)
if(MSVC)
    target_compile_options(ers PUBLIC /Zc:preprocessor)
endif()

target_include_directories(ers SYSTEM PUBLIC
    "${EXTRACT_DIR}/SDK/Include/Common"
    "${EXTRACT_DIR}/SDK/Include/Ers"
    "${EXTRACT_DIR}/SDK/Include_Minimal"
)

if(CMAKE_CXX_COMPILER_ID STREQUAL "GNU")
    target_link_libraries(ers PUBLIC "${EXTRACT_DIR}/bin/GNU/libers-engine.so")
    target_link_libraries(ers PUBLIC atomic)
elseif(CMAKE_CXX_COMPILER_ID STREQUAL "Clang")
    target_link_libraries(ers PUBLIC "${EXTRACT_DIR}/bin/Clang/libers-engine.so")
    target_link_libraries(ers PUBLIC atomic)
elseif(CMAKE_CXX_COMPILER_ID STREQUAL "MSVC")
    target_link_libraries(ers PUBLIC "${EXTRACT_DIR}/lib/MSVC/ers-engine.lib")
endif()

# Helper function to automatically copy ers-engine DLL or so file to build directory
function(ERS_copy_dll_so target)
    add_custom_command(TARGET ${target} POST_BUILD
        COMMAND ${CMAKE_COMMAND} -E copy_directory
        "${EXTRACT_DIR}/bin/${CMAKE_CXX_COMPILER_ID}"
        $<TARGET_FILE_DIR:${target}>
    )
endfunction()

# Example projects / applications
add_subdirectory(a_wealth_of_rows)
add_subdirectory(mover_model)
add_subdirectory(mover_model_sync)
add_subdirectory(custom_debugger)
