#!/bin/bash
usage="Usage: $(basename "$0") [OPTION]... 
Run the build with your installed toolchain to build the given target.

Example: ./$(basename "$0") -t docs

where:
    -h prints this help
    -m the official \"product name\" of the module for wich the build should be done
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


while getopts 'm:v:t:h' flag
do
    case "${flag}" in
        h) echo "${usage}" 
           exit;;
        m) moduleName=${OPTARG};;
        v) moduleVersion=${OPTARG};;
        t) makeTarget=${OPTARG};;
    esac
done

export COPYRIGHT_YEAR=$(date '+%Y')
export MODULE_NAME="${moduleName}"
export MODULE_VERSION="${moduleVersion}"

make ${makeTarget}
