#!/bin/bash
usage="Usage: $(basename "$0") [OPTION]... 
Run the docker container (contains the whole toolchain required) to build the given target.

Example: ./$(basename "$0") -i test:snapshot -p ../../.. -t docs

where:
    -h prints this help
    -i the name of the docker image that should be used
    -m the official \"product name\" of the module for wich the build should be done
    -p the path to the project directory from which the target should be build; 
       defaults to ./
    -t the target that should be build; 'target' directory is created within the given project directory
       cleanDocs             - cleans the target directory of the docs build
       cleanDeveloperGuides  - cleans the target directory of the 'Developer Guides' build
       cleanOperationsManual - cleans the target directory of the 'Operations Manual' build
       developerGuides       - builds the 'Developer Guides' 
       docs                  - builds all documentation
       operationsManual      - builds the 'Operations Manual' 
    -v the release version of the module for wich the build should be done
"

projectDir="."
moduleName="MODULE_NAME"
moduleVersion="MODULE_VERSION"

while getopts 'i:m:p:t:v:h' flag
do
    case "${flag}" in
        h) echo "${usage}" 
           exit;;
        i) image=${OPTARG};;
        p) projectDir=${OPTARG};;
        t) makeTarget=${OPTARG};;
        m) moduleName=${OPTARG};;
        v) moduleVersion=${OPTARG};;
    esac
done

docker run -it --rm \
    -e MODULE_NAME="${moduleName}" \
    -e MODULE_VERSION="${moduleVersion}" \
    -e COPYRIGHT_YEAR=$(date '+%Y')  \
    --mount type=bind,source=$(realpath ${projectDir}),target=/home/root/project ${image} \
    make ${makeTarget}
