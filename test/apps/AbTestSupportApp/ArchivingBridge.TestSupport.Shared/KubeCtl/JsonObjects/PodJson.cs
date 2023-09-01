
namespace ArchivingBridge.TestSupport.Shared.KubeCtl.JsonObjects
{

  public class PodJson
  {
    public string apiVersion { get; set; }
    public Item[] items { get; set; }
    public string kind { get; set; }
    public ResMetadata metadata { get; set; }
  }

  public class ResMetadata
  {
    public string resourceVersion { get; set; }
  }

  public class Item
  {
    public string apiVersion { get; set; }
    public string kind { get; set; }
    public Metadata metadata { get; set; }
    public Spec spec { get; set; }
    public Status status { get; set; }
  }

  public class Metadata
  {
    public Annotations annotations { get; set; }
    public DateTime creationTimestamp { get; set; }
    public string generateName { get; set; }
    public Labels labels { get; set; }
    public string name { get; set; }
    public string _namespace { get; set; }
    public Ownerreference[] ownerReferences { get; set; }
    public string resourceVersion { get; set; }
    public string uid { get; set; }
  }

  public class Annotations
  {
    public string checksumconfig { get; set; }
    public string checksumsecret { get; set; }
  }

  public class Labels
  {
    public string app { get; set; }
    public string buildVersion { get; set; }
    public string podtemplatehash { get; set; }
  }

  public class Ownerreference
  {
    public string apiVersion { get; set; }
    public bool blockOwnerDeletion { get; set; }
    public bool controller { get; set; }
    public string kind { get; set; }
    public string name { get; set; }
    public string uid { get; set; }
  }

  public class Spec
  {
    public Container[] containers { get; set; }
    public string dnsPolicy { get; set; }
    public bool enableServiceLinks { get; set; }
    public Imagepullsecret[] imagePullSecrets { get; set; }
    public string nodeName { get; set; }
    public string preemptionPolicy { get; set; }
    public int priority { get; set; }
    public string restartPolicy { get; set; }
    public string schedulerName { get; set; }
    public Securitycontext securityContext { get; set; }
    public string serviceAccount { get; set; }
    public string serviceAccountName { get; set; }
    public int terminationGracePeriodSeconds { get; set; }
    public Toleration[] tolerations { get; set; }
    public Volume[] volumes { get; set; }
  }

  public class Securitycontext
  {
  }

  public class Container
  {
    public Envfrom[] envFrom { get; set; }
    public string image { get; set; }
    public string imagePullPolicy { get; set; }
    public Livenessprobe livenessProbe { get; set; }
    public string name { get; set; }
    public Port[] ports { get; set; }
    public Readinessprobe readinessProbe { get; set; }
    public Resources resources { get; set; }
    public Securitycontext1 securityContext { get; set; }
    public string terminationMessagePath { get; set; }
    public string terminationMessagePolicy { get; set; }
    public Volumemount[] volumeMounts { get; set; }
    public Env[] env { get; set; }
  }

  public class Livenessprobe
  {
    public int failureThreshold { get; set; }
    public int initialDelaySeconds { get; set; }
    public int periodSeconds { get; set; }
    public int successThreshold { get; set; }
    public Tcpsocket tcpSocket { get; set; }
    public int timeoutSeconds { get; set; }
    public Httpget httpGet { get; set; }
  }

  public class Tcpsocket
  {
    public int port { get; set; }
  }

  public class Httpget
  {
    public string path { get; set; }
    public int port { get; set; }
    public string scheme { get; set; }
  }

  public class Readinessprobe
  {
    public int failureThreshold { get; set; }
    public int initialDelaySeconds { get; set; }
    public int periodSeconds { get; set; }
    public int successThreshold { get; set; }
    public Tcpsocket1 tcpSocket { get; set; }
    public int timeoutSeconds { get; set; }
    public Httpget1 httpGet { get; set; }
  }

  public class Tcpsocket1
  {
    public int port { get; set; }
  }

  public class Httpget1
  {
    public string path { get; set; }
    public int port { get; set; }
    public string scheme { get; set; }
  }

  public class Resources
  {
  }

  public class Securitycontext1
  {
    public bool allowPrivilegeEscalation { get; set; }
    public int runAsGroup { get; set; }
    public int runAsUser { get; set; }
  }

  public class Envfrom
  {
    public Configmapref configMapRef { get; set; }
    public Secretref secretRef { get; set; }
  }

  public class Configmapref
  {
    public string name { get; set; }
  }

  public class Secretref
  {
    public string name { get; set; }
  }

  public class Port
  {
    public int containerPort { get; set; }
    public string name { get; set; }
    public string protocol { get; set; }
  }

  public class Volumemount
  {
    public string mountPath { get; set; }
    public string name { get; set; }
    public string subPath { get; set; }
    public bool readOnly { get; set; }
  }

  public class Env
  {
    public string name { get; set; }
    public string value { get; set; }
    public Valuefrom valueFrom { get; set; }
  }

  public class Valuefrom
  {
    public Secretkeyref secretKeyRef { get; set; }
  }

  public class Secretkeyref
  {
    public string key { get; set; }
    public string name { get; set; }
  }

  public class Imagepullsecret
  {
    public string name { get; set; }
  }

  public class Toleration
  {
    public string effect { get; set; }
    public string key { get; set; }
    public string _operator { get; set; }
    public int tolerationSeconds { get; set; }
  }

  public class Volume
  {
    public Configmap configMap { get; set; }
    public string name { get; set; }
    public Projected projected { get; set; }
    public Persistentvolumeclaim persistentVolumeClaim { get; set; }
  }

  public class Configmap
  {
    public int defaultMode { get; set; }
    public Item1[] items { get; set; }
    public string name { get; set; }
    public bool optional { get; set; }
  }

  public class Item1
  {
    public string key { get; set; }
    public string path { get; set; }
  }

  public class Projected
  {
    public int defaultMode { get; set; }
    public Source[] sources { get; set; }
  }

  public class Source
  {
    public Serviceaccounttoken serviceAccountToken { get; set; }
    public Configmap1 configMap { get; set; }
    public Downwardapi downwardAPI { get; set; }
  }

  public class Serviceaccounttoken
  {
    public int expirationSeconds { get; set; }
    public string path { get; set; }
  }

  public class Configmap1
  {
    public Item2[] items { get; set; }
    public string name { get; set; }
  }

  public class Item2
  {
    public string key { get; set; }
    public string path { get; set; }
  }

  public class Downwardapi
  {
    public Item3[] items { get; set; }
  }

  public class Item3
  {
    public Fieldref fieldRef { get; set; }
    public string path { get; set; }
  }

  public class Fieldref
  {
    public string apiVersion { get; set; }
    public string fieldPath { get; set; }
  }

  public class Persistentvolumeclaim
  {
    public string claimName { get; set; }
  }

  public class Status
  {
    public Condition[] conditions { get; set; }
    public Containerstatus[] containerStatuses { get; set; }
    public string hostIP { get; set; }
    public string phase { get; set; }
    public string podIP { get; set; }
    public Podip[] podIPs { get; set; }
    public string qosClass { get; set; }
    public DateTime startTime { get; set; }
  }

  public class Condition
  {
    public object lastProbeTime { get; set; }
    public DateTime lastTransitionTime { get; set; }
    public string status { get; set; }
    public string type { get; set; }
  }

  public class Containerstatus
  {
    public string containerID { get; set; }
    public string image { get; set; }
    public string imageID { get; set; }
    public Laststate lastState { get; set; }
    public string name { get; set; }
    public bool ready { get; set; }
    public int restartCount { get; set; }
    public bool started { get; set; }
    public State state { get; set; }
  }

  public class Laststate
  {
    public Terminated terminated { get; set; }
  }

  public class Terminated
  {
    public string containerID { get; set; }
    public int exitCode { get; set; }
    public DateTime finishedAt { get; set; }
    public string reason { get; set; }
    public DateTime startedAt { get; set; }
  }

  public class State
  {
    public Running running { get; set; }
  }

  public class Running
  {
    public DateTime startedAt { get; set; }
  }

  public class Podip
  {
    public string ip { get; set; }
  }

}
