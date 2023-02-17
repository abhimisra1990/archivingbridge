currentDir:=$(shell pwd)

all: docs

cleanAll: cleanDocs

docs: operationsManual developerGuides

cleanDocs: cleanOperationsManual cleanDeveloperGuides

cleanOperationsManual:
	#######################################
	#        CLEAN OPERATIONS MANUAL      #
	#######################################
	cd 40_operations-manual && $(MAKE) cleanAll

operationsManual: cleanOperationsManual
	#######################################
	#        BUILD OPERATIONS MANUAL      #
	#######################################
	cd 40_operations-manual && $(MAKE)

cleanDeveloperGuides: 
	#######################################
	#        CLEAN DEVELOPER GUIDES       #
	#######################################
	cd 50_developer-guides && $(MAKE) cleanAll

developerGuides: cleanDeveloperGuides
	#######################################
	#        BUILD DEVELOPER GUIDES       #
	#######################################
	cd 50_developer-guides && $(MAKE)