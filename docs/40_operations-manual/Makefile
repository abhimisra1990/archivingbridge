targetDir:=../../../target/operations_manual

all: asciidoc pdf html

cleanAll: cleanHtml cleanPdf
	######## CLEAN OPERATIONS MANUAL ########
	rm -rf $(targetDir)

cleanHtml:
	######## CLEAN HTML ######## 
	rm -rf $(targetDir)/html

html: cleanHtml
	######## BUILD HTML ########
	mkdir -p $(targetDir)/html/_images
	find .. -wholename '*/_images/*.*' -exec cp -v '{}' '$(targetDir)/html/_images' ';'
	asciidoctor operations_manual.adoc \
		-a MODULE_NAME='$(MODULE_NAME)' \
		-a MODULE_VERSION='$(MODULE_VERSION)' \
		-a COPYRIGHT_YEAR='$(COPYRIGHT_YEAR)' \
		-b html5 -d book -o $(targetDir)/html/operations_manual.html

asciidoc: 
	echo TODO

cleanPdf:
	######## CLEAN PDF ######## 
	rm -rf $(targetDir)/pdf

pdf: cleanPdf
	######## BUILD PDF ######## 
	mkdir -p $(targetDir)/pdf/workspace
	# copy all src files to pdf workspace 
	cp -r .. $(targetDir)/pdf/workspace
	# copy images to central folder within pdf workspace
	mkdir -p $(targetDir)/pdf/workspace/40_operations-manual/_images
	find .. -wholename '*/_images/*.*' -exec cp -v '{}' '$(targetDir)/pdf/workspace/40_operations-manual/_images' ';'
	# create PDF
	asciidoctor-pdf \
		-a pdf-theme=$(targetDir)/pdf/workspace/.asciidoc-config/themes/pdf.yml \
		-a pdf-fontsdir=$(targetDir)/pdf/workspace/.asciidoc-config/fonts \
		-a MODULE_NAME='$(MODULE_NAME)' \
		-a MODULE_VERSION='$(MODULE_VERSION)' \
		-a COPYRIGHT_YEAR='$(COPYRIGHT_YEAR)' \
		-o $(targetDir)/pdf/operations_manual.pdf \
		$(targetDir)/pdf/workspace/40_operations-manual/operations_manual.adoc
	# remove pdf/workspace
	rm -rf $(targetDir)/pdf/workspace

