
ArchivingBridge Test Support Command Line App README:
---------------------------------------

Usage: AbTestSupportCmdApp  [system name, e.g. default] [directory path, e.g. /tmp/BundlesCache] [(optional) local copy path, e.g. ./ZipFiles] [(optional) local csv file name, e.g. DirEntries1.CSV]

	* system name ... is the context name in the local .kube config file ("C:\Users\<UserName>\.kube\config"), make sure it is set properly in KUBECONFIG environment variable
	* directory path ... is the directory you want the get the entries listed from and to be downloaded from, if you specify a local copy path
	* (optional) local copy path ... is the local path where the files of the remote directory will be copied to
	* (optional) local csv file name ... is the name of the csv file which contains the entries from the remote directory with file name, last change date and file size
	
For DEV Stage it can be called on a local pc e.g. like this:

AbTestSupportCmdApp.exe si0vmc4560 /mnt/smb ./ZipFiles dir1.csv

It will copy all files from "/mnt/smb" to local directory "ZipFiles" and will create a CSV file with name "dir1.csv" inside the current local path with all remote directory entries.
